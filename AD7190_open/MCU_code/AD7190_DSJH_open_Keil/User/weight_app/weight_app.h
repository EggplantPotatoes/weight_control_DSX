/*
 * weight_app.h
 *
 *  Created on: Jul 18, 2026
 *      Author:
 */

#ifndef WEIGHT_APP_WEIGHT_APP_H_
#define WEIGHT_APP_WEIGHT_APP_H_

#include "main.h"

#define KG_FULL_SCALL 2.0						// 重量满量程 KG
#define SENSITIVITY  2							// 灵敏度 mV/V
#define mV_FULL_SCALL SENSITIVITY * 5			// 重量满量程输出的mV
#define VREF_P 5.0								 // 参考电源正  V
#define GAIN     128
#define DEFAULT_K_CONVERT    0.001f //计算转换系数 16777216 = 2的24次方

#define OUT_FRE    50    //数据输出频率

typedef struct
{
	int32_t ad_org;
	int32_t ad_filter1;
	int32_t ad_filter2;
	int32_t e_ad_value;
	int32_t zero_offset;  //零点偏置
	float K_convert;
	float weight_value;
	uint16_t out_fre_cnt;

}WEIGHT_Def;

extern  WEIGHT_Def weight;

void user_Delay_us(uint32_t nus);
void weight_app_init(void);
void set_zero_offset(void);
void standardization_fama(float standard_weight);
void weight_app(void);
#endif /* WEIGHT_APP_WEIGHT_APP_H_ */
