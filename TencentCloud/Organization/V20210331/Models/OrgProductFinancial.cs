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

namespace TencentCloud.Organization.V20210331.Models
{
    using System.Collections.Generic;

    public class OrgProductFinancial : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 产品Code。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProductName")]
        public string ProductName{ get; set; }

        /// <summary>
        /// 产品名。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProductCode")]
        public string ProductCode{ get; set; }

        /// <summary>
        /// 产品消耗，单位：元。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalCost")]
        public float? TotalCost{ get; set; }

        /// <summary>
        /// 占比%。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Ratio")]
        public string Ratio{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ProductName", this.ProductName);
            this.SetParamSimple(map, prefix + "ProductCode", this.ProductCode);
            this.SetParamSimple(map, prefix + "TotalCost", this.TotalCost);
            this.SetParamSimple(map, prefix + "Ratio", this.Ratio);
        }
    }
}

