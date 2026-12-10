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

namespace TencentCloud.Ocr.V20181119.Models
{
    using System.Collections.Generic;

    public class LicensePlateOCRResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>识别出的车牌号码。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Number")]
        public string Number{ get; set; }

        /// <summary>
        /// <p>置信度，0 - 100 之间。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Confidence")]
        public long? Confidence{ get; set; }

        /// <summary>
        /// <p>文本行在原图片中的像素坐标框。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Rect")]
        public Rect Rect{ get; set; }

        /// <summary>
        /// <p>识别出的车牌颜色，目前支持颜色包括 “白”、“黑”、“蓝”、“绿”、“黄”、“黄绿”、“临牌”、“喷漆”、“其它”。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Color")]
        public string Color{ get; set; }

        /// <summary>
        /// <p>全部车牌信息。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LicensePlateInfos")]
        public LicensePlateInfo[] LicensePlateInfos{ get; set; }

        /// <summary>
        /// <p>车牌类别， 如： 标准实体车牌、非标准实体车牌、临牌，喷漆车牌  示例值：实体车牌</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LicensePlateCategory")]
        public string LicensePlateCategory{ get; set; }

        /// <summary>
        /// 唯一请求 ID，由服务端生成，每次请求都会返回（若请求因其他原因未能抵达服务端，则该次请求不会获得 RequestId）。定位问题时需要提供该次请求的 RequestId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Number", this.Number);
            this.SetParamSimple(map, prefix + "Confidence", this.Confidence);
            this.SetParamObj(map, prefix + "Rect.", this.Rect);
            this.SetParamSimple(map, prefix + "Color", this.Color);
            this.SetParamArrayObj(map, prefix + "LicensePlateInfos.", this.LicensePlateInfos);
            this.SetParamSimple(map, prefix + "LicensePlateCategory", this.LicensePlateCategory);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

