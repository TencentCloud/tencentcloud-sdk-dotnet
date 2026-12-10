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

namespace TencentCloud.Postgres.V20170312.Models
{
    using System.Collections.Generic;

    public class DedicatedCluster : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 专属集群ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DedicatedClusterId")]
        public string DedicatedClusterId{ get; set; }

        /// <summary>
        /// 专属集群名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// 专属集群所在可用区
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Zone")]
        public string Zone{ get; set; }

        /// <summary>
        /// 灾备集群
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StandbyDedicatedClusterSet")]
        public string[] StandbyDedicatedClusterSet{ get; set; }

        /// <summary>
        /// 实例数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceCount")]
        public long? InstanceCount{ get; set; }

        /// <summary>
        /// Cpu总数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CpuTotal")]
        public long? CpuTotal{ get; set; }

        /// <summary>
        /// Cpu可用数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CpuAvailable")]
        public long? CpuAvailable{ get; set; }

        /// <summary>
        /// 内存总量，单位GB
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemTotal")]
        public long? MemTotal{ get; set; }

        /// <summary>
        /// 内存可用量，单位GB
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemAvailable")]
        public long? MemAvailable{ get; set; }

        /// <summary>
        /// 磁盘总量，单位GB
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiskTotal")]
        public long? DiskTotal{ get; set; }

        /// <summary>
        /// 磁盘可用量，单位GB
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiskAvailable")]
        public long? DiskAvailable{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DedicatedClusterId", this.DedicatedClusterId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Zone", this.Zone);
            this.SetParamArraySimple(map, prefix + "StandbyDedicatedClusterSet.", this.StandbyDedicatedClusterSet);
            this.SetParamSimple(map, prefix + "InstanceCount", this.InstanceCount);
            this.SetParamSimple(map, prefix + "CpuTotal", this.CpuTotal);
            this.SetParamSimple(map, prefix + "CpuAvailable", this.CpuAvailable);
            this.SetParamSimple(map, prefix + "MemTotal", this.MemTotal);
            this.SetParamSimple(map, prefix + "MemAvailable", this.MemAvailable);
            this.SetParamSimple(map, prefix + "DiskTotal", this.DiskTotal);
            this.SetParamSimple(map, prefix + "DiskAvailable", this.DiskAvailable);
        }
    }
}

