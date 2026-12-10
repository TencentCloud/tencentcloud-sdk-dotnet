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

namespace TencentCloud.Live.V20180801.Models
{
    using System.Collections.Generic;

    public class WatermarkInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 水印 ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WatermarkId")]
        public long? WatermarkId{ get; set; }

        /// <summary>
        /// 水印图片 URL。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PictureUrl")]
        public string PictureUrl{ get; set; }

        /// <summary>
        /// 显示位置，X 轴偏移。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("XPosition")]
        public long? XPosition{ get; set; }

        /// <summary>
        /// 显示位置，Y 轴偏移。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("YPosition")]
        public long? YPosition{ get; set; }

        /// <summary>
        /// 水印名称。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WatermarkName")]
        public string WatermarkName{ get; set; }

        /// <summary>
        /// 当前状态。0：未使用，1:使用中。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public long? Status{ get; set; }

        /// <summary>
        /// 添加时间。
        /// 注：此字段为北京时间（UTC+8时区）。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// 水印宽。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Width")]
        public long? Width{ get; set; }

        /// <summary>
        /// 水印高。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Height")]
        public long? Height{ get; set; }

        /// <summary>
        /// 背景水印宽。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackgroundWidth")]
        public long? BackgroundWidth{ get; set; }

        /// <summary>
        /// 背景水印高。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackgroundHeight")]
        public long? BackgroundHeight{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "WatermarkId", this.WatermarkId);
            this.SetParamSimple(map, prefix + "PictureUrl", this.PictureUrl);
            this.SetParamSimple(map, prefix + "XPosition", this.XPosition);
            this.SetParamSimple(map, prefix + "YPosition", this.YPosition);
            this.SetParamSimple(map, prefix + "WatermarkName", this.WatermarkName);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "Width", this.Width);
            this.SetParamSimple(map, prefix + "Height", this.Height);
            this.SetParamSimple(map, prefix + "BackgroundWidth", this.BackgroundWidth);
            this.SetParamSimple(map, prefix + "BackgroundHeight", this.BackgroundHeight);
        }
    }
}

