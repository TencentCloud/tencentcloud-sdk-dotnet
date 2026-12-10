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

namespace TencentCloud.Hai.V20230812.Models
{
    using System.Collections.Generic;

    public class ItemPrice : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 原单价，元
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UnitPrice")]
        public float? UnitPrice{ get; set; }

        /// <summary>
        /// 折扣后单价，元
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiscountUnitPrice")]
        public float? DiscountUnitPrice{ get; set; }

        /// <summary>
        /// 折扣
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Discount")]
        public float? Discount{ get; set; }

        /// <summary>
        /// 单位：时/月
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChargeUnit")]
        public string ChargeUnit{ get; set; }

        /// <summary>
        /// 商品数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Amount")]
        public ulong? Amount{ get; set; }

        /// <summary>
        /// 原价
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OriginPrice")]
        public float? OriginPrice{ get; set; }

        /// <summary>
        /// 折扣价
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiscountPrice")]
        public float? DiscountPrice{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "UnitPrice", this.UnitPrice);
            this.SetParamSimple(map, prefix + "DiscountUnitPrice", this.DiscountUnitPrice);
            this.SetParamSimple(map, prefix + "Discount", this.Discount);
            this.SetParamSimple(map, prefix + "ChargeUnit", this.ChargeUnit);
            this.SetParamSimple(map, prefix + "Amount", this.Amount);
            this.SetParamSimple(map, prefix + "OriginPrice", this.OriginPrice);
            this.SetParamSimple(map, prefix + "DiscountPrice", this.DiscountPrice);
        }
    }
}

