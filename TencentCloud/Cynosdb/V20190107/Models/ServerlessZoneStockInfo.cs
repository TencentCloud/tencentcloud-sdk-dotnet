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

namespace TencentCloud.Cynosdb.V20190107.Models
{
    using System.Collections.Generic;

    public class ServerlessZoneStockInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 可用区
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Zone")]
        public string Zone{ get; set; }

        /// <summary>
        /// 存储量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StockCount")]
        public long? StockCount{ get; set; }

        /// <summary>
        /// 是否包含库存
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HasStock")]
        public bool? HasStock{ get; set; }

        /// <summary>
        /// 从可用区库存信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SlaveZoneStockInfos")]
        public SlaveZoneStockInfo[] SlaveZoneStockInfos{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Zone", this.Zone);
            this.SetParamSimple(map, prefix + "StockCount", this.StockCount);
            this.SetParamSimple(map, prefix + "HasStock", this.HasStock);
            this.SetParamArrayObj(map, prefix + "SlaveZoneStockInfos.", this.SlaveZoneStockInfos);
        }
    }
}

