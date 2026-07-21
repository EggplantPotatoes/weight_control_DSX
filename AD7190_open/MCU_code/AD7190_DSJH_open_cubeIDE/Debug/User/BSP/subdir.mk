################################################################################
# Automatically-generated file. Do not edit!
# Toolchain: GNU Tools for STM32 (12.3.rel1)
################################################################################

# Add inputs and outputs from these tool invocations to the build variables 
C_SRCS += \
../User/BSP/flash.c \
../User/BSP/user_uart.c 

OBJS += \
./User/BSP/flash.o \
./User/BSP/user_uart.o 

C_DEPS += \
./User/BSP/flash.d \
./User/BSP/user_uart.d 


# Each subdirectory must supply rules for building sources it contributes
User/BSP/%.o User/BSP/%.su User/BSP/%.cyclo: ../User/BSP/%.c User/BSP/subdir.mk
	arm-none-eabi-gcc "$<" -mcpu=cortex-m3 -std=gnu11 -g3 -DDEBUG -DUSE_HAL_DRIVER -DSTM32F103xB -c -I../Core/Inc -I../Drivers/STM32F1xx_HAL_Driver/Inc -I../Drivers/STM32F1xx_HAL_Driver/Inc/Legacy -I../Drivers/CMSIS/Device/ST/STM32F1xx/Include -I../Drivers/CMSIS/Include -I"H:/Hejundong/My_product/weight_AD7190/source_code/AD7190_DSJH_open/User/AD7190" -I"H:/Hejundong/My_product/weight_AD7190/source_code/AD7190_DSJH_open/User/BSP" -I"H:/Hejundong/My_product/weight_AD7190/source_code/AD7190_DSJH_open/User/cmd" -I"H:/Hejundong/My_product/weight_AD7190/source_code/AD7190_DSJH_open/User/filter_data" -I"H:/Hejundong/My_product/weight_AD7190/source_code/AD7190_DSJH_open/User/weight_app" -O0 -ffunction-sections -fdata-sections -Wall -fstack-usage -fcyclomatic-complexity -MMD -MP -MF"$(@:%.o=%.d)" -MT"$@" --specs=nano.specs -mfloat-abi=soft -mthumb -o "$@"

clean: clean-User-2f-BSP

clean-User-2f-BSP:
	-$(RM) ./User/BSP/flash.cyclo ./User/BSP/flash.d ./User/BSP/flash.o ./User/BSP/flash.su ./User/BSP/user_uart.cyclo ./User/BSP/user_uart.d ./User/BSP/user_uart.o ./User/BSP/user_uart.su

.PHONY: clean-User-2f-BSP

