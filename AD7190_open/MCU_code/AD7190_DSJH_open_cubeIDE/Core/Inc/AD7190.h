#ifndef __AD7190_H__
#define __AD7190_H__

#ifdef __cplusplus
extern "C" {
#endif

#include "main.h"
#include "soft_SPI.h"
#include "stdio.h"

#define AD7190_SYNC_HIGH()    HAL_GPIO_WritePin(ADC_SYNC_GPIO_Port, ADC_SYNC_Pin, GPIO_PIN_SET)
#define AD7190_SYNC_LOW()     HAL_GPIO_WritePin(ADC_SYNC_GPIO_Port, ADC_SYNC_Pin, GPIO_PIN_RESET)

#define AD7190_CS_HIGH()     HAL_GPIO_WritePin(ADC_CS_GPIO_Port, ADC_CS_Pin, GPIO_PIN_SET)
#define AD7190_CS_LOW()      HAL_GPIO_WritePin(ADC_CS_GPIO_Port, ADC_CS_Pin, GPIO_PIN_RESET)

#define AD7190_SCLK_HIGH()   HAL_GPIO_WritePin(ADC_SCLK_GPIO_Port, ADC_SCLK_Pin, GPIO_PIN_SET)
#define AD7190_SCLK_LOW()    HAL_GPIO_WritePin(ADC_SCLK_GPIO_Port, ADC_SCLK_Pin, GPIO_PIN_RESET)

#define AD7190_DIN_HIGH()    HAL_GPIO_WritePin(ADC_DIN_GPIO_Port, ADC_DIN_Pin, GPIO_PIN_SET)
#define AD7190_DIN_LOW()     HAL_GPIO_WritePin(ADC_DIN_GPIO_Port, ADC_DIN_Pin, GPIO_PIN_RESET)

#define AD7190_DOUT_READ()   HAL_GPIO_ReadPin(ADC_DOUT_GPIO_Port, ADC_DOUT_Pin)

typedef enum
{
    AD7190_CH_AIN1_AIN2 = 0,
    AD7190_CH_AIN3_AIN4 = 1,
    AD7190_CH_AIN1_COM  = 2,
    AD7190_CH_AIN2_COM  = 3,
    AD7190_CH_TEMP      = 4,
    AD7190_CH_AIN2_AIN3 = 5,
    AD7190_CH_AIN1_AIN3 = 6,
    AD7190_CH_SHORT     = 7
} AD7190_ChannelTypeDef;

typedef enum
{
    AD7190_GAIN_1     = 0,
    AD7190_GAIN_2     = 1,
    AD7190_GAIN_4     = 2,
    AD7190_GAIN_8     = 3,
    AD7190_GAIN_16    = 4,
    AD7190_GAIN_32    = 5,
    AD7190_GAIN_64    = 6,
    AD7190_GAIN_128   = 7
} AD7190_GainTypeDef;

typedef enum
{
    AD7190_RATE_4800HZ   = 0,
    AD7190_RATE_2420HZ   = 1,
    AD7190_RATE_1200HZ   = 2,
    AD7190_RATE_600HZ    = 3,
    AD7190_RATE_300HZ    = 4,
    AD7190_RATE_150HZ    = 5,
    AD7190_RATE_75HZ     = 6,
    AD7190_RATE_50HZ     = 7,
    AD7190_RATE_60HZ     = 8,
    AD7190_RATE_50HZ_2   = 9,
    AD7190_RATE_40HZ     = 10,
    AD7190_RATE_33HZ     = 11,
    AD7190_RATE_19HZ     = 12,
    AD7190_RATE_16HZ     = 13,
    AD7190_RATE_12HZ     = 14,
    AD7190_RATE_10HZ     = 15
} AD7190_RateTypeDef;

typedef struct
{
    AD7190_ChannelTypeDef channel;
    AD7190_GainTypeDef    gain;
    AD7190_RateTypeDef    rate;
    uint8_t              bipolar;
    uint8_t              buffer;
    uint8_t              burn;
    uint8_t              refdet;
    uint8_t              chop;
    uint8_t              extclk;
    uint8_t              clock;
} AD7190_ConfigTypeDef;

#define AD7190_COMM_WREG    0x00
#define AD7190_COMM_WREG_SHIFT  5
#define AD7190_COMM_READ    0x40
#define AD7190_COMM_CREAD   0x08

#define AD7190_REG_COMM     0x00
#define AD7190_REG_STAT     0x01
#define AD7190_REG_MODE     0x02
#define AD7190_REG_CONF     0x03
#define AD7190_REG_DATA     0x04
#define AD7190_REG_ID       0x05
#define AD7190_REG_OFFSET   0x06
#define AD7190_REG_FULL_SCALE  0x07

#define AD7190_MODE_CONT    0x00
#define AD7190_MODE_SINGLE  0x01
#define AD7190_MODE_IDLE    0x02
#define AD7190_MODE_PWRDN  0x03
#define AD7190_MODE_CAL_INT 0x04
#define AD7190_MODE_CAL_INT_FULL 0x05
#define AD7190_MODE_CAL_SYS 0x06
#define AD7190_MODE_CAL_SYS_FULL 0x07

#define AD7190_CONF_CHAN(x) (x & 0x07)
#define AD7190_CONF_GAIN(x) ((x & 0x07) << 8)
#define AD7190_CONF_BIPOLAR  (1 << 12)
#define AD7190_CONF_BUFFER   (1 << 13)
#define AD7190_CONF_BURN     (1 << 14)
#define AD7190_CONF_REFDET   (1 << 15)
#define AD7190_CONF_CHOP     (1 << 13)
#define AD7190_CONF_EXTCLK   (1 << 12)
#define AD7190_CONF_CLKSRC(x) ((x & 0x03) << 6)
#define AD7190_CONF_RATE(x)  (x & 0x0F)

#define AD7190_STAT_RDY      (1 << 7)
#define AD7190_STAT_ERR     (1 << 6)
#define AD7190_STAT_NOREF   (1 << 5)
#define AD7190_STAT_PARITY  (1 << 4)

#define AD7190_ID            0xA9

void AD7190_Init(void);
void AD7190_Reset(void);
uint8_t AD7190_ReadID(void);
uint8_t AD7190_ReadStatus(void);
uint32_t AD7190_ReadData(void);
void AD7190_Config(AD7190_ConfigTypeDef *config);
void AD7190_SetMode(uint8_t mode);
void AD7190_SetChannel(AD7190_ChannelTypeDef channel);
void AD7190_SetGain(AD7190_GainTypeDef gain);
void AD7190_SetRate(AD7190_RateTypeDef rate);
void AD7190_StartContinuousConversion(void);
void AD7190_StartSingleConversion(void);
uint32_t AD7190_GetRawData(void);
float AD7190_GetVoltage(uint32_t rawData, float vref);
void AD7190_Calibrate(AD7190_ChannelTypeDef channel, uint8_t fullScale);
uint8_t AD7190_IsDataReady(void);

#ifdef __cplusplus
}
#endif

#endif
