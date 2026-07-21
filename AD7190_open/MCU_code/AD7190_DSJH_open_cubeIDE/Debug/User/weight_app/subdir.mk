################################################################################
# Automatically-generated file. Do not edit!
# Toolchain: GNU Tools for STM32 (12.3.rel1)
################################################################################

# Add inputs and outputs from these tool invocations to the build variables 
C_SRCS += \
../User/weight_app/weight_app.c 

OBJS += \
./User/weight_app/weight_app.o 

C_DEPS += \
./User/weight_app/weight_app.d 


# Each subdirectory must supply rules for building sources it contributes
User/weight_app/%.o User/weight_app/%.su User/weight_app/%.cyclo: ../User/weight_app/%.c User/weight_app/subdir.mk
	arm-none-eabi-gcc "$<" -mcpu=cortex-m3 -std=gnu11 -g3 -DDEBUG -DUSE_HAL_DRIVER -DSTM32F103xB -c -I../Core/Inc -I../Drivers/STM32F1xx_HAL_Driver/Inc -I../Drivers/STM32F1xx_HAL_Driver/Inc/Legacy -I../Drivers/CMSIS/Device/ST/STM32F1xx/Include -I../Drivers/CMSIS/Include -I"H:/Hejundong/My_product/weight_AD7190/source_code/AD7190_DSJH_open/User/AD7190" -I"H:/Hejundong/My_product/weight_AD7190/source_code/AD7190_DSJH_open/User/BSP" -I"H:/Hejundong/My_product/weight_AD7190/source_code/AD7190_DSJH_open/User/cmd" -I"H:/Hejundong/My_product/weight_AD7190/source_code/AD7190_DSJH_open/User/filter_data" -I"H:/Hejundong/My_product/weight_AD7190/source_code/AD7190_DSJH_open/User/weight_app" -O0 -ffunction-sections -fdata-sections -Wall -fstack-usage -fcyclomatic-complexity -MMD -MP -MF"$(@:%.o=%.d)" -MT"$@" --specs=nano.specs -mfloat-abi=soft -mthumb -o "$@"

clean: clean-User-2f-weight_app

clean-User-2f-weight_app:
	-$(RM) ./User/weight_app/weight_app.cyclo ./User/weight_app/weight_app.d ./User/weight_app/weight_app.o ./User/weight_app/weight_app.su

.PHONY: clean-User-2f-weight_app

