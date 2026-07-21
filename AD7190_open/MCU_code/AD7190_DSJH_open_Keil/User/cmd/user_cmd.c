/*
 * user_cmd.c
 *
 *  Created on: Apr 1, 2024
 *      Author: liu
 */
#include "user_cmd.h"
#include "stdio.h"
#include "string.h"
#include "stdlib.h"
#include "weight_app.h"

#define user_cmd_debug 1

extern UART_HandleTypeDef huart1;
#define cmd_printf printf

/// @brief 校准
/// @param context
/// @param argc
/// @param argv
/// @return
int cmd_set_standard_weight(void *context, int argc, char **argv)
{
	float standardization_weight;
// 在这里执行 read 命令的逻辑
#if user_cmd_debug
    cmd_printf("cmd_res_read...parm-num:%d\n", argc);
#endif
    if (argc >= 1)
    {
    	standardization_weight = atof(argv[0]);
    	standardization_fama(standardization_weight);
    }
    return 0; // 返回执行结果，根据需要进行修改
}
/// @brief 复位
/// @param context
/// @param argc
/// @param argv
/// @return test ok  24.4.3 liu
int cmd_reset(void *context, int argc, char **argv)
{
// 在这里执行 read 命令的逻辑
#if user_cmd_debug
    cmd_printf("cmd_reset...parm-num:%d\n", argc);
#endif

    return 0; // 返回执行结果，根据需要进行修改
}

int cmd_restore(void *context, int argc, char **argv)
{
// 在这里执行 read 命令的逻辑
#if user_cmd_debug
    cmd_printf("cmd_reset...parm-num:%d\n", argc);
#endif



    return 0; // 返回执行结果，根据需要进行修改
}

/// @brief 读ad 值
/// @param context
/// @param argc
/// @param argv
/// @return
int cmd_set_zero(void *context, int argc, char **argv)
{
// 在这里执行 read 命令的逻辑
#if user_cmd_debug
    cmd_printf("cmd_ad_read...parm-num:%d\n", argc);
#endif

    set_zero_offset();

    return 0; // 返回执行结果，根据需要进行修改
}


int cmd_version_read(void *context, int argc, char **argv)
{
// 在这里执行 read 命令的逻辑
#if user_cmd_debug
    cmd_printf("cmd_version_read...parm-num:%d\n", argc);
#endif

    return 0; // 返回执行结果，根据需要进行修改
}



static console_cmds_t cmds[] = {
    {"set_standard", cmd_set_standard_weight, NULL},
    {"reset", cmd_reset, NULL},
	{"restore", cmd_restore, NULL},
    {"set_zero", cmd_set_zero, NULL},


};
/*console*/
static bsp_console_parm console_parm = {
    .uart_port = &huart1,
    .tbl = (console_cmds_t *)cmds,
    .prompt = 0,
    .head = {0}};

void user_cmd_init(void)
{
    char addr_str[10] = {0};

    strcpy(console_parm.head, addr_str);

    console_driver_init(&console_parm);
    for (int i = 1; i < sizeof(cmds) / (sizeof(console_cmds_t)); i++) // 链表初始化
    {
        cmds[i - 1].argv1_tbl = &cmds[i];
    }
}
int user_cmd_recive_bytes(uint8_t *data, int len)
{
    int ret = 0;
    ret = cmd_console_hande(data, len);

    return ret;
}

void user_cmd_console_process()
{
}
