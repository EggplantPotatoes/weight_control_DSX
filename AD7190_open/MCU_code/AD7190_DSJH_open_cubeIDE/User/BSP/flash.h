/*
 * @FilePath: \stm32f103_ads1232\user_bsp\flash.h
 * @brief: 
 * @author: liumingming
 * @Date: 2024-04-23 16:08:27
 * @Version: 1.0
 */
#ifndef _FLASH_H
#define _FLASH_H

#include "main.h"

#define STM32_FLASH_SIZE 128 // 芯片flash大小
#if STM32_FLASH_SIZE < 256
#define STM_SECTOR_SIZE 1024 // �ֽ�
#else
#define STM_SECTOR_SIZE 2048
#endif
#define STM32_FLASH_BASE 0x08000000      // STM32 FLASH起始地址
#define USER_FLASH_ADDR_START 0x0801FC00 // 用户使用的flash起始地址

#define USER_UPDATE_FLAG_ADDR  USER_FLASH_ADDR_START
#define WEIGHT_STORAGE_FLASH_ADDR   USER_FLASH_ADDR_START+10

#define USER_OFFSET_1 WEIGHT_STORAGE_FLASH_ADDR // 零点存储位置 4 uint16_t
#define STANDARDIZATION_1 USER_OFFSET_1 + 4     // 标定系数存储位置 4 uint16_t


void STMFLASH_Write_NoCheck(uint32_t WriteAddr, uint16_t *pBuffer, uint16_t NumToWrite);
void STMFLASH_Write(uint32_t WriteAddr, uint16_t *pBuffer, uint16_t NumToWrite);
uint16_t STMFLASH_ReadHalfWord(uint32_t faddr);
void STMFLASH_Read(uint32_t ReadAddr, uint16_t *pBuffer, uint16_t NumToRead);
int FLASH_ErasePage(uint32_t pageAddress, uint32_t nbPages);

void flash_write_float(uint32_t addr, float num);
void flash_read_float(uint32_t addr,float *num);

#endif
