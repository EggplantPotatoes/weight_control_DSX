/*
 * user_uart.h
 *
 *  Created on: Sep 22, 2023
 *      Author: smile
 */

#ifndef USER_UART_H_
#define USER_UART_H_

#include "main.h"

#define SIZE   50

typedef struct
{
	uint8_t ReceiveBuff[SIZE]; // 接收缓存数组
	uint8_t ReceiveCount;	 // 计算接收到的数据有多少字节
	uint16_t timecount;		 // 有多久没有接收到字节，数据断续的时间
	uint8_t timerun;		 // 断续时间是否开始累加
	uint8_t ReceiveComplete; // 一帧数据接收完成标志
	uint8_t Receive_num;

} CMD_UART;

extern CMD_UART cmd_uart;

void print_uart_init(void);
uint8_t uart1_Receive_one_byte(void);
uint8_t uart2_Receive_one_byte(void);
void set_uart1_baud(uint16_t baud);
void uart1_send_data(uint8_t *data, uint16_t len);
void cmd_uart_timeout(void);

#endif /* USER_UART_H_ */
