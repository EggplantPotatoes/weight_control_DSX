/*
 * weight_app.c
 *
 *  Created on: Jul 18, 2026
 *      Author:
 */

#include "weight_app.h"
#include "AD7190.h"
#include "flash.h"
#include "data_filter.h"
#include <stdio.h>

WEIGHT_Def weight;


void user_Delay_us(uint32_t nus)
{
    uint32_t Delay = nus * 10;
    do
    {
        __NOP();
    }
    while (Delay --);
}


void weight_app_init(void)
{

	uint16_t flash_read[4] = {0x00, 0x00, 0x00, 0x00};
    float k_temp;

	STMFLASH_Read(USER_OFFSET_1, flash_read, 2); // 读取0点
	user_Delay_us(200);
	weight.zero_offset = (flash_read[0] << 16) + flash_read[1];
	if ((flash_read[0] == 0xffff) && (flash_read[1] == 0xffff)) // 初次上电
	{
		weight.zero_offset = 0;
	}

	flash_read_float(STANDARDIZATION_1,&k_temp);
	weight.K_convert = k_temp;
	STMFLASH_Read(STANDARDIZATION_1, flash_read, 2); // 标定的K值
	user_Delay_us(200);
	if ((flash_read[0] == 0xffff) && (flash_read[1] == 0xffff))
	{
		weight.K_convert = DEFAULT_K_CONVERT;
	}



}


void set_zero_offset(void)
{
	uint16_t flash_write[2] = {0x00, 0x00};

	weight.zero_offset = weight.ad_filter2;
	flash_write[0] = weight.zero_offset >> 16;
	flash_write[1] = weight.zero_offset;
	STMFLASH_Write(USER_OFFSET_1, flash_write, 2);


}

void standardization_fama(float standard_weight)
{
//	uint16_t flash_write_2[2] = {0x00, 0x00};

	float k_temp;
//	uint16_t fama_temp;

	weight.K_convert = standard_weight / weight.e_ad_value;
	k_temp = weight.K_convert;
	flash_write_float(STANDARDIZATION_1,k_temp);

//	fama_temp = (uint32_t) standard_weight;
//	flash_write_2[0] = fama_temp >> 16;
//	flash_write_2[1] = fama_temp;
//	STMFLASH_Write(FAMA_ADDR, flash_write_2, 2);



}


void weight_app(void)
{

    weight.ad_org = AD7190_ReadData();

    //滤波
    weight.ad_filter1 = A_Filter(weight.ad_org);
    weight.ad_filter2 = window_filter(weight.ad_filter1,ad1_window_buf,WIN_NUM);

    //计算
    weight.e_ad_value = weight.ad_filter2 - weight.zero_offset;
    weight.weight_value = weight.e_ad_value * weight.K_convert;
    //输出
    weight.out_fre_cnt ++;
    if(weight.out_fre_cnt>OUT_FRE)
    {
    	weight.out_fre_cnt = 0;
    	printf("simples:%f,%f\n", (float)weight.weight_value, (float)weight.e_ad_value);

    }


}

