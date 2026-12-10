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

namespace TencentCloud.Nexa.V20260713.Models
{
    using System.Collections.Generic;

    public class SearchSpec : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>是否启用搜索引擎。注意：创建流程按 Search 结构是否存在判断，传入本结构即启用，本字段当前不参与判断。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Enable")]
        public bool? Enable{ get; set; }

        /// <summary>
        /// <p>search 数据面组件的 CPU 核数，单位：核。必填，须为大于 0 的整数，且与 Memory 组合命中 DescribeSpecs（Engine=Search）返回的档位，否则返回 InvalidParameterValue.Spec。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Cpu")]
        public long? Cpu{ get; set; }

        /// <summary>
        /// <p>search 数据面组件的内存大小，单位：GB。必填，须为大于 0 的整数，且与 Cpu 组合命中售卖档位。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Memory")]
        public long? Memory{ get; set; }

        /// <summary>
        /// <p>search 数据面组件的节点数，单位：个，最小 1。searchmaster 为管控组件，其副本数由实例的 DeployMode 决定（高可用版 3、单节点版 1），不取本字段。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeCount")]
        public long? NodeCount{ get; set; }

        /// <summary>
        /// <p>search 数据面组件的磁盘容量，单位：GB；不传时使用默认值 20GB。仅作用于 search 组件，searchmaster 始终使用管控侧默认磁盘。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiskSize")]
        public long? DiskSize{ get; set; }

        /// <summary>
        /// <p>Search 数据面组件的存储类型，取值须在该引擎 DescribeSpecs（Engine=Search）返回的 DiskTypes 内，常见 CLOUD_PREMIUM、CLOUD_SSD、CLOUD_HSSD、LOCAL_SSD。不传默认 CLOUD_SSD，不会沿用实例顶层 DiskType</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageType")]
        public string StorageType{ get; set; }

        /// <summary>
        /// <p>是否额外部署 SearchDashboard（Kibana 类）组件，默认 false。该组件规格固定为 1C1G 单节点，不接受调用方指定。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableDashboard")]
        public bool? EnableDashboard{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Enable", this.Enable);
            this.SetParamSimple(map, prefix + "Cpu", this.Cpu);
            this.SetParamSimple(map, prefix + "Memory", this.Memory);
            this.SetParamSimple(map, prefix + "NodeCount", this.NodeCount);
            this.SetParamSimple(map, prefix + "DiskSize", this.DiskSize);
            this.SetParamSimple(map, prefix + "StorageType", this.StorageType);
            this.SetParamSimple(map, prefix + "EnableDashboard", this.EnableDashboard);
        }
    }
}

