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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class MachineSystem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>CPU信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Cpu")]
        public string Cpu{ get; set; }

        /// <summary>
        /// <p>CPU使用率</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CpuLoad")]
        public string CpuLoad{ get; set; }

        /// <summary>
        /// <p>CPU负载指标</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CpuLoadNum")]
        public string CpuLoadNum{ get; set; }

        /// <summary>
        /// <p>CPU核数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CpuSize")]
        public ulong? CpuSize{ get; set; }

        /// <summary>
        /// <p>磁盘使用率</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiskLoad")]
        public string DiskLoad{ get; set; }

        /// <summary>
        /// <p>磁盘大小(MB)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiskSize")]
        public ulong? DiskSize{ get; set; }

        /// <summary>
        /// <p>首次采集时间（Unix时间戳）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FirstTime")]
        public long? FirstTime{ get; set; }

        /// <summary>
        /// <p>是否新增</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsNew")]
        public long? IsNew{ get; set; }

        /// <summary>
        /// <p>主机基本信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MachineInfo")]
        public MachineBaseInfo MachineInfo{ get; set; }

        /// <summary>
        /// <p>内存使用率</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemLoad")]
        public string MemLoad{ get; set; }

        /// <summary>
        /// <p>内存大小(MB)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemSize")]
        public ulong? MemSize{ get; set; }

        /// <summary>
        /// <p>分区数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PartitionCount")]
        public ulong? PartitionCount{ get; set; }

        /// <summary>
        /// <p>数据更新时间（Unix时间戳）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public long? UpdateTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Cpu", this.Cpu);
            this.SetParamSimple(map, prefix + "CpuLoad", this.CpuLoad);
            this.SetParamSimple(map, prefix + "CpuLoadNum", this.CpuLoadNum);
            this.SetParamSimple(map, prefix + "CpuSize", this.CpuSize);
            this.SetParamSimple(map, prefix + "DiskLoad", this.DiskLoad);
            this.SetParamSimple(map, prefix + "DiskSize", this.DiskSize);
            this.SetParamSimple(map, prefix + "FirstTime", this.FirstTime);
            this.SetParamSimple(map, prefix + "IsNew", this.IsNew);
            this.SetParamObj(map, prefix + "MachineInfo.", this.MachineInfo);
            this.SetParamSimple(map, prefix + "MemLoad", this.MemLoad);
            this.SetParamSimple(map, prefix + "MemSize", this.MemSize);
            this.SetParamSimple(map, prefix + "PartitionCount", this.PartitionCount);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
        }
    }
}

