#include "flash.h"
#include "string.h"

uint16_t STMFLASH_ReadHalfWord(uint32_t faddr)
{
	return *(__IO uint16_t *)faddr;
}

void STMFLASH_Write_NoCheck(uint32_t WriteAddr, uint16_t *pBuffer, uint16_t NumToWrite)
{
	uint16_t i;
	for (i = 0; i < NumToWrite; i++)
	{
		HAL_FLASH_Program(FLASH_TYPEPROGRAM_HALFWORD, WriteAddr, pBuffer[i]);
		WriteAddr += 2;
	}
}

/**
 @brief 内部Flash页擦除
 @param pageAddress -[in] 擦除的起始地址
 @param nbPages -[in] 擦除页数
 @return 0 - 成功；-1 - 失败
*/
int FLASH_ErasePage(uint32_t pageAddress, uint32_t nbPages)
{
	uint32_t pageError = 0;
	FLASH_EraseInitTypeDef eraseInit;
	eraseInit.TypeErase = FLASH_TYPEERASE_PAGES;
	eraseInit.PageAddress = pageAddress;
	eraseInit.Banks = FLASH_BANK_1;
	eraseInit.NbPages = nbPages;
	if (HAL_FLASHEx_Erase(&eraseInit, &pageError) != HAL_OK)
	{
		return -1;
	}
	return 0;
}

void STMFLASH_Write(uint32_t WriteAddr, uint16_t *pBuffer, uint16_t NumToWrite)
{
	static uint16_t STMFLASH_BUF[STM_SECTOR_SIZE / 2];
	uint32_t secpos;
	uint16_t secoff;
	uint16_t secremain;
	uint16_t i;
	uint32_t offaddr;
	if (WriteAddr < STM32_FLASH_BASE || (WriteAddr >= (STM32_FLASH_BASE + 1024 * STM32_FLASH_SIZE)))
		return;
	HAL_FLASH_Unlock();
	offaddr = WriteAddr - USER_FLASH_ADDR_START;
	secpos = offaddr / STM_SECTOR_SIZE;
	secoff = (offaddr % STM_SECTOR_SIZE) / 2;
	secremain = STM_SECTOR_SIZE / 2 - secoff;
	if (NumToWrite <= secremain)
		secremain = NumToWrite;
	while (1)
	{
		STMFLASH_Read(secpos * STM_SECTOR_SIZE + USER_FLASH_ADDR_START, STMFLASH_BUF, STM_SECTOR_SIZE / 2);
		for (i = 0; i < secremain; i++)
		{
			if (STMFLASH_BUF[secoff + i] != 0XFFFF)
				break;
		}
		if (i < secremain)
		{
			FLASH_ErasePage(secpos * STM_SECTOR_SIZE + USER_FLASH_ADDR_START, 1);
			for (i = 0; i < secremain; i++)
			{
				STMFLASH_BUF[i + secoff] = pBuffer[i];
			}
			STMFLASH_Write_NoCheck(secpos * STM_SECTOR_SIZE + USER_FLASH_ADDR_START, STMFLASH_BUF, STM_SECTOR_SIZE / 2);
		}
		else
			STMFLASH_Write_NoCheck(WriteAddr, pBuffer, secremain);
		if (NumToWrite == secremain)
			break;
		else
		{
			secpos++;
			secoff = 0;
			pBuffer += secremain;
			WriteAddr += secremain * 2;
			NumToWrite -= secremain;
			if (NumToWrite > (STM_SECTOR_SIZE / 2))
				secremain = STM_SECTOR_SIZE / 2;
			else
				secremain = NumToWrite;
		}
	};
	HAL_FLASH_Lock();
}

void STMFLASH_Read(uint32_t ReadAddr, uint16_t *pBuffer, uint16_t NumToRead)
{
	uint16_t i;
	for (i = 0; i < NumToRead; i++)
	{
		pBuffer[i] = STMFLASH_ReadHalfWord(ReadAddr);
		ReadAddr += 2;
	}
}

void flash_write_float(uint32_t addr, float num)
 {
	 uint16_t farray[2];
	 memcpy(farray,&num,4);
	 STMFLASH_Write(addr, farray, 2);
 }

void flash_read_float(uint32_t addr,float *num)
 {
	  float fa;

	  uint16_t farray[2];
	  STMFLASH_Read(addr, (uint16_t *)farray,2);
	  memcpy(&fa,farray,4);
	  (*num) = fa;
 }
