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

namespace TencentCloud.Tke.V20180525.Models
{
    using System.Collections.Generic;

    public class CreateClusterMaintenanceWindowAndExclusionsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 集群ID，可以从容器服务集群控制台获取（https://console.cloud.tencent.com/tke2/cluster）。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterID")]
        public string ClusterID{ get; set; }

        /// <summary>
        /// 维护开始时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaintenanceTime")]
        public string MaintenanceTime{ get; set; }

        /// <summary>
        /// 维护时长（小时）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Duration")]
        public long? Duration{ get; set; }

        /// <summary>
        /// 维护周期（一周中的哪几天），支持的参数值如下：
        /// 
        /// - MO：周一
        /// - TU：周二
        /// - WE：周三
        /// - TH：周四
        /// - FR：周五
        /// - SA：周六
        /// - SU：周日
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DayOfWeek")]
        public string[] DayOfWeek{ get; set; }

        /// <summary>
        /// 维护排除项
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Exclusions")]
        public MaintenanceExclusion[] Exclusions{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ClusterID", this.ClusterID);
            this.SetParamSimple(map, prefix + "MaintenanceTime", this.MaintenanceTime);
            this.SetParamSimple(map, prefix + "Duration", this.Duration);
            this.SetParamArraySimple(map, prefix + "DayOfWeek.", this.DayOfWeek);
            this.SetParamArrayObj(map, prefix + "Exclusions.", this.Exclusions);
        }
    }
}

