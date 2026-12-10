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

    public class GeneralFastOCRResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 检测到的文本信息，具体内容请点击左侧链接。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TextDetections")]
        public TextDetection[] TextDetections{ get; set; }

        /// <summary>
        /// 检测到的语言，目前支持的语种范围为：简体中文、繁体中文、英文、日文、韩文。未来将陆续新增对更多语种的支持。
        /// 返回结果含义为：zh - 中英混合，jap - 日文，kor - 韩文。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Language")]
        public string Language{ get; set; }

        /// <summary>
        /// 图片旋转角度（角度制），文本的水平方向为0°；顺时针为正，逆时针为负
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Angel")]
        public float? Angel{ get; set; }

        /// <summary>
        /// 图片为PDF时，返回PDF的总页数，默认为0
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PdfPageSize")]
        public long? PdfPageSize{ get; set; }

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
            this.SetParamArrayObj(map, prefix + "TextDetections.", this.TextDetections);
            this.SetParamSimple(map, prefix + "Language", this.Language);
            this.SetParamSimple(map, prefix + "Angel", this.Angel);
            this.SetParamSimple(map, prefix + "PdfPageSize", this.PdfPageSize);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

