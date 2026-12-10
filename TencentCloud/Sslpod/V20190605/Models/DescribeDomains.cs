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

namespace TencentCloud.Sslpod.V20190605.Models
{
    using System.Collections.Generic;

    public class DescribeDomains : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 列表数据
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Result")]
        public DomainSiteInfo[] Result{ get; set; }

        /// <summary>
        /// 搜索出来的数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SearchTotal")]
        public long? SearchTotal{ get; set; }

        /// <summary>
        /// 总数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Total")]
        public long? Total{ get; set; }

        /// <summary>
        /// 允许的监控数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllowMonitoringCount")]
        public long? AllowMonitoringCount{ get; set; }

        /// <summary>
        /// 当前监控的数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CurrentMonitoringCount")]
        public long? CurrentMonitoringCount{ get; set; }

        /// <summary>
        /// 允许添加域名总数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllowMaxAddDomain")]
        public long? AllowMaxAddDomain{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArrayObj(map, prefix + "Result.", this.Result);
            this.SetParamSimple(map, prefix + "SearchTotal", this.SearchTotal);
            this.SetParamSimple(map, prefix + "Total", this.Total);
            this.SetParamSimple(map, prefix + "AllowMonitoringCount", this.AllowMonitoringCount);
            this.SetParamSimple(map, prefix + "CurrentMonitoringCount", this.CurrentMonitoringCount);
            this.SetParamSimple(map, prefix + "AllowMaxAddDomain", this.AllowMaxAddDomain);
        }
    }
}

