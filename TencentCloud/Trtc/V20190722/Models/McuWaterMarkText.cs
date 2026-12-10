/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

namespace TencentCloud.Trtc.V20190722.Models
{
    using System.Collections.Generic;

    public class McuWaterMarkText : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 文字水印内容。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Text")]
        public string Text{ get; set; }

        /// <summary>
        /// 水印在输出时的宽。单位为像素值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WaterMarkWidth")]
        public ulong? WaterMarkWidth{ get; set; }

        /// <summary>
        /// 水印在输出时的高。单位为像素值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WaterMarkHeight")]
        public ulong? WaterMarkHeight{ get; set; }

        /// <summary>
        /// 水印在输出时的X偏移。单位为像素值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LocationX")]
        public ulong? LocationX{ get; set; }

        /// <summary>
        /// 水印在输出时的Y偏移。单位为像素值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LocationY")]
        public ulong? LocationY{ get; set; }

        /// <summary>
        /// 字体大小
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FontSize")]
        public ulong? FontSize{ get; set; }

        /// <summary>
        /// 字体颜色，默认为白色。常用的颜色有： 红色：0xcc0033。 黄色：0xcc9900。 绿色：0xcccc33。 蓝色：0x99CCFF。 黑色：0x000000。 白色：0xFFFFFF。 灰色：0x999999。	
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FontColor")]
        public string FontColor{ get; set; }

        /// <summary>
        /// 字体背景色，不配置默认为透明。常用的颜色有： 红色：0xcc0033。 黄色：0xcc9900。 绿色：0xcccc33。 蓝色：0x99CCFF。 黑色：0x000000。 白色：0xFFFFFF。 灰色：0x999999。	
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackGroundColor")]
        public string BackGroundColor{ get; set; }

        /// <summary>
        /// 动态水印类型，默认为0。0:关闭；1:随机位置，每秒变动一次；2:边界扫描反弹，每帧变动一次。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DynamicPosType")]
        public ulong? DynamicPosType{ get; set; }

        /// <summary>
        /// 水印在输出时的层级，不填默认为0。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZOrder")]
        public ulong? ZOrder{ get; set; }

        /// <summary>
        /// 水印字体，不填默认为Tencent。支持设置以下值： Tencent （默认） SourceHanSans
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Font")]
        public string Font{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Text", this.Text);
            this.SetParamSimple(map, prefix + "WaterMarkWidth", this.WaterMarkWidth);
            this.SetParamSimple(map, prefix + "WaterMarkHeight", this.WaterMarkHeight);
            this.SetParamSimple(map, prefix + "LocationX", this.LocationX);
            this.SetParamSimple(map, prefix + "LocationY", this.LocationY);
            this.SetParamSimple(map, prefix + "FontSize", this.FontSize);
            this.SetParamSimple(map, prefix + "FontColor", this.FontColor);
            this.SetParamSimple(map, prefix + "BackGroundColor", this.BackGroundColor);
            this.SetParamSimple(map, prefix + "DynamicPosType", this.DynamicPosType);
            this.SetParamSimple(map, prefix + "ZOrder", this.ZOrder);
            this.SetParamSimple(map, prefix + "Font", this.Font);
        }
    }
}

