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

namespace TencentCloud.Aca.V20210323.Models
{
    using System.Collections.Generic;

    public class SmartDrugInfoData : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 药品名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DrugName")]
        public string DrugName{ get; set; }

        /// <summary>
        /// 规格
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Specifications")]
        public string Specifications{ get; set; }

        /// <summary>
        /// 批准文号
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApprovalNumber")]
        public string ApprovalNumber{ get; set; }

        /// <summary>
        /// 生产厂家
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Manufacturer")]
        public string Manufacturer{ get; set; }

        /// <summary>
        /// 药品ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DrugId")]
        public string DrugId{ get; set; }

        /// <summary>
        /// 诊断
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Diagnosis")]
        public string Diagnosis{ get; set; }

        /// <summary>
        /// 年龄
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Age")]
        public float? Age{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DrugName", this.DrugName);
            this.SetParamSimple(map, prefix + "Specifications", this.Specifications);
            this.SetParamSimple(map, prefix + "ApprovalNumber", this.ApprovalNumber);
            this.SetParamSimple(map, prefix + "Manufacturer", this.Manufacturer);
            this.SetParamSimple(map, prefix + "DrugId", this.DrugId);
            this.SetParamSimple(map, prefix + "Diagnosis", this.Diagnosis);
            this.SetParamSimple(map, prefix + "Age", this.Age);
        }
    }
}

