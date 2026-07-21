#include "AD7190.h"
#include "soft_SPI.h"
#include "stdio.h"

#define AD7190_COMM_WEN      0x80
#define AD7190_COMM_WRITE    0x00
#define AD7190_COMM_READ     0x40
#define AD7190_COMM_CREAD    0x08

uint8_t AD7190_status = 0;
uint8_t AD7190_status_read = 0;
void AD7190_Init(void)
{
    AD7190_SYNC_HIGH();
    AD7190_Reset();

    uint8_t chipID = AD7190_ReadID();
    if((chipID&0x0F) == 0x4) //ID 低4位 =4
    {
        printf("AD7190 ID: 0x%02X OK!\r\n", chipID);
    }
    else
    {
        printf("AD7190 ID: 0x%02X Error!\r\n", chipID);
    }

    //写模式寄存器
    ADC_CS_LOW();
    ADC_SPI_Write_Byte(0x08);//向模式寄存器写入24Bit配置数据
    ADC_SPI_Write_Byte(0x08);//MR23-MR16   连续转换模式，时钟选择内部4.92MHZ
	  ADC_SPI_Write_Byte(0x80);//MR15-MR8   SINC3滤波器,0延迟,60Hz滤波
	  ADC_SPI_Write_Byte(0x30);//MR7-MR0      100Hz

    ADC_CS_HIGH();

    //读模式寄存器
    ADC_CS_LOW();
    ADC_SPI_Write_Byte(0x48);
    uint32_t AD7190_Read_mode = ADC_SPI_Read_3_Byte();
    printf("mode_reg=%.6x\r\n",AD7190_Read_mode);
    ADC_CS_HIGH();

    //写配置寄存器
    ADC_CS_LOW();
    ADC_SPI_Write_Byte(0x10);//向配置寄存器写入24Bit配置数据
    ADC_SPI_Write_Byte(0x00);//CON23-CON16   斩波禁用，REF1电压基准
    ADC_SPI_Write_Byte(0x01);//CON15-CON8    使能通道AIN1和AIN2
	ADC_SPI_Write_Byte(0x07);  //禁止激励电流，关闭基准电压检测，开启输入缓冲，双极性，放大倍数128

    //CON7-CON0  0x00:GAIN=1;
    //0x03:GAIN=8;
    //0x04:GAIN=16;
    //0x07:GAIN=128; (GAIN=128时，输入范围为+-39.06mV)
    ADC_CS_HIGH();

    //读取配置寄存器的数值
    ADC_CS_LOW();
    ADC_SPI_Write_Byte(0x50);
    uint32_t AD7190_Read_config = ADC_SPI_Read_3_Byte();
    printf("con_reg=%.6x\r\n",AD7190_Read_config);
    ADC_CS_HIGH();

    //GPOCON寄存器（GPIO 寄存器）
    ADC_CS_LOW();
    ADC_SPI_Write_Byte(0x28);//
    ADC_SPI_Write_Byte(0x40);//
    ADC_CS_HIGH();

    //读GPOCON寄存器
    ADC_CS_LOW();
    ADC_SPI_Write_Byte(0x68);
    uint8_t AD7190_Read_temp = ADC_SPI_Read_Byte();
    printf("GPOCON=%.6x\r\n",AD7190_Read_temp);
    ADC_CS_HIGH();
}

void AD7190_Reset(void)
{
    uint8_t i;
    ADC_CS_LOW();
    for(i = 0; i < 5; i++)
    {
        ADC_SPI_Write_Byte(0xFF);
    }
    ADC_CS_HIGH();

    SPI_Delay_ms(100);
}

uint8_t AD7190_ReadID(void)
{
    uint8_t id;
    uint8_t command = 0x60;
    ADC_CS_LOW();
    ADC_SPI_Write_Byte(command);
    SPI_Delay_us(50);
    id = ADC_SPI_Read_Byte();
    SPI_Delay_us(50);
    ADC_CS_HIGH();
    return id;
}

uint8_t AD7190_ReadStatus(void)
{
    uint8_t status;
    ADC_CS_LOW();
    ADC_SPI_Write_Byte(0x40);
    SPI_Delay_us(50);
    status = ADC_SPI_Read_Byte();
    SPI_Delay_us(50);
    ADC_CS_HIGH();
    return status;
}

uint8_t AD7190_IsDataReady(void)
{
    uint8_t status;
    ADC_CS_LOW();
    ADC_SPI_Write_Byte(0x40);
    SPI_Delay_us(2);
    status = ADC_SPI_Read_Byte();
    AD7190_status_read = status;
    ADC_CS_HIGH();
    return (status & 0x80) ? 0 : 1;
}

int32_t AD7190_ReadData(void)
{
    int32_t AD7190_Read32,result;

    while(!AD7190_IsDataReady());

    ADC_CS_LOW();
    ADC_SPI_Write_Byte(0x58);
    SPI_Delay_us(2);
    AD7190_Read32 = ADC_SPI_Read_3_Byte();

//    result = (int32_t)(AD7190_Read32 << 8) >> 8;  //符号位处理

//    printf("AD7190_DATA  =  %d\r\n",AD7190_Read32);
    ADC_CS_HIGH();
    return AD7190_Read32;


}


