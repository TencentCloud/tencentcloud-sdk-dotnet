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

namespace TencentCloud.Sqlserver.V20180328.Models
{
    using System.Collections.Generic;

    public class Price : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 包年包月参考价格，单位-分
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrepaidPrice")]
        public ulong? PrepaidPrice{ get; set; }

        /// <summary>
        /// 包年包月价格单位，M-月
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrepaidPriceUnit")]
        public string PrepaidPriceUnit{ get; set; }

        /// <summary>
        /// 按量付费价格，单位-分
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PostpaidPrice")]
        public ulong? PostpaidPrice{ get; set; }

        /// <summary>
        /// 按量付费价格单位，H-小时
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PostpaidPriceUnit")]
        public string PostpaidPriceUnit{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "PrepaidPrice", this.PrepaidPrice);
            this.SetParamSimple(map, prefix + "PrepaidPriceUnit", this.PrepaidPriceUnit);
            this.SetParamSimple(map, prefix + "PostpaidPrice", this.PostpaidPrice);
            this.SetParamSimple(map, prefix + "PostpaidPriceUnit", this.PostpaidPriceUnit);
        }
    }
}

