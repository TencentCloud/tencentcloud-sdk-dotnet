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

    public class PassInvoiceInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>通行费车牌号；数电通行费源字段 cph 写入该字段。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NumberPlate")]
        public string NumberPlate{ get; set; }

        /// <summary>
        /// <p>通行费类型；数电通行费源字段 cllx 写入该字</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// <p>通行日期起</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PassDateBegin")]
        public string PassDateBegin{ get; set; }

        /// <summary>
        /// <p>通行日期止</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PassDateEnd")]
        public string PassDateEnd{ get; set; }

        /// <summary>
        /// <p>税收分类编码</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaxClassifyCode")]
        public string TaxClassifyCode{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "NumberPlate", this.NumberPlate);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "PassDateBegin", this.PassDateBegin);
            this.SetParamSimple(map, prefix + "PassDateEnd", this.PassDateEnd);
            this.SetParamSimple(map, prefix + "TaxClassifyCode", this.TaxClassifyCode);
        }
    }
}

