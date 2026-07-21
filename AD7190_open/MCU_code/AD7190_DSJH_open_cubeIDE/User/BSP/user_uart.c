/*
 * user_uart.c
 *
 *  Created on: Sep 22, 2023
 *      Author: smile
 */

#include "user_uart.h"
#include "stdio.h"

extern UART_HandleTypeDef huart1;

//uint8_t StaMessages[4] = {0x11, 0x22, 0x33, 0x44};
uint8_t RxBuffer[5];

uint8_t uart_RxBuffer[10];

CMD_UART cmd_uart;

/**
 * 函数功能: 重定向c库函数printf到DEBUG_USARTx
 * 输入参数: 无
 * 返 回 值: 无
 * 说    明：无
 */
int fputc(int ch, FILE *f)
{
  HAL_UART_Transmit(&huart1, (uint8_t *)&ch, 1, 0xffff);
  return ch;
}

/**
 * 函数功能: 重定向c库函数getchar,scanf到DEBUG_USARTx
 * 输入参数: 无
 * 返 回 值: 无
 * 说    明：无
 */
int fgetc(FILE *f)
{
  uint8_t ch = 0;
  HAL_UART_Receive(&huart1, &ch, 1, 0xffff);
  return ch;
}
//重写printf函数
int _write(int32_t file, uint8_t *ptr, int32_t len)
{
	HAL_UART_Transmit(&huart1, ptr, len, HAL_MAX_DELAY);
  return len;
}

//串口初始化
void print_uart_init(void)
{

//  HAL_UART_Transmit_IT(&huart1, (uint8_t *)StaMessages, sizeof(StaMessages));
  HAL_UART_Receive_IT(&huart1, (uint8_t *)RxBuffer, 1); // 调用中断接收函数，接收长度设为1，接收一个字节进一次中断

}


//uint8_t uart1_Receive_one_byte(void)
//{
//	return RxBuffer[0];
//}

void uart1_send_data(uint8_t *data, uint16_t len)
{
	HAL_UART_Transmit(&huart1, data, len, 100); // 发送数据
}



void uart1_callback(void)
{
	uint8_t res = 0;
	res = RxBuffer[0];

	cmd_uart.ReceiveBuff[cmd_uart.ReceiveCount] = res;
	cmd_uart.ReceiveCount++;

	if(cmd_uart.ReceiveCount >=SIZE)
	{
		cmd_uart.ReceiveCount = 0;
	}
	if (cmd_uart.ReceiveCount == 1)
	{
		cmd_uart.timerun = 1;
	}

}

void cmd_uart_timeout(void)
{
	if (cmd_uart.timerun == 1)
	{
		cmd_uart.timecount++;
	}
	if (cmd_uart.timecount >= 100) //
	{
		cmd_uart.timerun = 0;
		cmd_uart.timecount = 0;
		cmd_uart.ReceiveComplete = 1;
		cmd_uart.Receive_num = cmd_uart.ReceiveCount;
		cmd_uart.ReceiveCount = 0;

	}

}



void HAL_UART_RxCpltCallback(UART_HandleTypeDef *huart)
{
	if(huart->Instance == USART1)
	{
		  UNUSED(huart);
		  HAL_UART_Receive_IT(&huart1, (uint8_t *)RxBuffer, 1);       // 再开启接收中断（因为里面中断只会触发一次，因此需要再次开启）
		  uart1_callback();
	}
}

