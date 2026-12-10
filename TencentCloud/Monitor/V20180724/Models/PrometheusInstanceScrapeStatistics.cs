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

namespace TencentCloud.Monitor.V20180724.Models
{
    using System.Collections.Generic;

    public class PrometheusInstanceScrapeStatistics : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 实例ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// 每秒被采集的点数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScrapedRate")]
        public float? ScrapedRate{ get; set; }

        /// <summary>
        /// 集群指标列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Clusters")]
        public PrometheusClusterScrapeStatistics[] Clusters{ get; set; }

        /// <summary>
        /// 非容器指标列表
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Global")]
        public PrometheusClusterScrapeStatistics[] Global{ get; set; }

        /// <summary>
        /// 过滤前的每秒指标采集速率
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SamplesRate")]
        public float? SamplesRate{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "ScrapedRate", this.ScrapedRate);
            this.SetParamArrayObj(map, prefix + "Clusters.", this.Clusters);
            this.SetParamArrayObj(map, prefix + "Global.", this.Global);
            this.SetParamSimple(map, prefix + "SamplesRate", this.SamplesRate);
        }
    }
}

