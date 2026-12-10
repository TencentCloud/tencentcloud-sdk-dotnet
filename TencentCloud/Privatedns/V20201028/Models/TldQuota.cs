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

namespace TencentCloud.Privatedns.V20201028.Models
{
    using System.Collections.Generic;

    public class TldQuota : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 总共额度
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Total")]
        public long? Total{ get; set; }

        /// <summary>
        /// 已使用额度
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Used")]
        public long? Used{ get; set; }

        /// <summary>
        /// 库存
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Stock")]
        public long? Stock{ get; set; }

        /// <summary>
        /// 用户限额
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Quota")]
        public long? Quota{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Total", this.Total);
            this.SetParamSimple(map, prefix + "Used", this.Used);
            this.SetParamSimple(map, prefix + "Stock", this.Stock);
            this.SetParamSimple(map, prefix + "Quota", this.Quota);
        }
    }
}

