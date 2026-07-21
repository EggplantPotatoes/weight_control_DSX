/*
 * user_cmd.h
 *
 *  Created on: Apr 1, 2024
 *      Author: liu
 */

#ifndef cmd_USER_cmd_H_
#define cmd_USER_cmd_H_



#include "cmd_driver.h"


void user_cmd_init(void);
int user_cmd_recive_bytes(uint8_t *data,int len);

#endif /* cmd_USER_cmd_H_ */
