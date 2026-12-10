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

    public class VatInvoiceOCRResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 检测到的文本信息，具体内容请点击左侧链接。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VatInvoiceInfos")]
        public TextVatInvoice[] VatInvoiceInfos{ get; set; }

        /// <summary>
        /// 明细条目。VatInvoiceInfos中关于明细项的具体条目。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Items")]
        public VatInvoiceItem[] Items{ get; set; }

        /// <summary>
        /// 默认值为0。如果图片为PDF时，返回PDF的总页数。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PdfPageSize")]
        public long? PdfPageSize{ get; set; }

        /// <summary>
        /// 图片旋转角度（角度制），文本的水平方向为0°；顺时针为正，逆时针为负。点击查看<a href="https://cloud.tencent.com/document/product/866/45139">如何纠正倾斜文本</a>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Angle")]
        public float? Angle{ get; set; }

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
            this.SetParamArrayObj(map, prefix + "VatInvoiceInfos.", this.VatInvoiceInfos);
            this.SetParamArrayObj(map, prefix + "Items.", this.Items);
            this.SetParamSimple(map, prefix + "PdfPageSize", this.PdfPageSize);
            this.SetParamSimple(map, prefix + "Angle", this.Angle);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

