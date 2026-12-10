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

    public class OtherInvoice : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 发票名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Title")]
        public string Title{ get; set; }

        /// <summary>
        /// 金额
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Total")]
        public string Total{ get; set; }

        /// <summary>
        /// 列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OtherInvoiceListItems")]
        public OtherInvoiceItem[] OtherInvoiceListItems{ get; set; }

        /// <summary>
        /// 表格
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OtherInvoiceTableItems")]
        public OtherInvoiceList[] OtherInvoiceTableItems{ get; set; }

        /// <summary>
        /// 发票日期
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Date")]
        public string Date{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Title", this.Title);
            this.SetParamSimple(map, prefix + "Total", this.Total);
            this.SetParamArrayObj(map, prefix + "OtherInvoiceListItems.", this.OtherInvoiceListItems);
            this.SetParamArrayObj(map, prefix + "OtherInvoiceTableItems.", this.OtherInvoiceTableItems);
            this.SetParamSimple(map, prefix + "Date", this.Date);
        }
    }
}

