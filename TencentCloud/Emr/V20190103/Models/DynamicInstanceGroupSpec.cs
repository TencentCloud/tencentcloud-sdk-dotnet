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

namespace TencentCloud.Emr.V20190103.Models
{
    using System.Collections.Generic;

    public class DynamicInstanceGroupSpec : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>group 名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>pod 数量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PodCount")]
        public long? PodCount{ get; set; }

        /// <summary>
        /// <p>最小节点数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MinNodes")]
        public long? MinNodes{ get; set; }

        /// <summary>
        /// <p>最大节点数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxNodes")]
        public long? MaxNodes{ get; set; }

        /// <summary>
        /// <p>是否开启存储配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageConfigEnabled")]
        public bool? StorageConfigEnabled{ get; set; }

        /// <summary>
        /// <p>headGroup:head;<br>workerGroup:worker</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupType")]
        public string GroupType{ get; set; }

        /// <summary>
        /// <p>CPU 核数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Cpu")]
        public long? Cpu{ get; set; }

        /// <summary>
        /// <p>内存(GB)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemSize")]
        public long? MemSize{ get; set; }

        /// <summary>
        /// <p>GPU类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GpuType")]
        public string GpuType{ get; set; }

        /// <summary>
        /// <p>GPU核数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Gpu")]
        public long? Gpu{ get; set; }

        /// <summary>
        /// <p>资源标签</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceLabels")]
        public string ResourceLabels{ get; set; }

        /// <summary>
        /// <p>环境变量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Env")]
        public NameValue[] Env{ get; set; }

        /// <summary>
        /// <p>标签</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Labels")]
        public NameValue[] Labels{ get; set; }

        /// <summary>
        /// <p>容忍度</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tolerations")]
        public Toleration[] Tolerations{ get; set; }

        /// <summary>
        /// <p>调度策略</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Scheduler")]
        public string Scheduler{ get; set; }

        /// <summary>
        /// <p>卷目录</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PersistentVolume")]
        public PersistentVolume PersistentVolume{ get; set; }

        /// <summary>
        /// <p>前置启动命令</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PreStartCommand")]
        public string PreStartCommand{ get; set; }

        /// <summary>
        /// <p>RayStart启动参数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RayStartParams")]
        public string RayStartParams{ get; set; }

        /// <summary>
        /// <p>gpu算力</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GpuCore")]
        public long? GpuCore{ get; set; }

        /// <summary>
        /// <p>显存</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GpuMemory")]
        public long? GpuMemory{ get; set; }

        /// <summary>
        /// <p>类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GpuShareScheme")]
        public string GpuShareScheme{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "PodCount", this.PodCount);
            this.SetParamSimple(map, prefix + "MinNodes", this.MinNodes);
            this.SetParamSimple(map, prefix + "MaxNodes", this.MaxNodes);
            this.SetParamSimple(map, prefix + "StorageConfigEnabled", this.StorageConfigEnabled);
            this.SetParamSimple(map, prefix + "GroupType", this.GroupType);
            this.SetParamSimple(map, prefix + "Cpu", this.Cpu);
            this.SetParamSimple(map, prefix + "MemSize", this.MemSize);
            this.SetParamSimple(map, prefix + "GpuType", this.GpuType);
            this.SetParamSimple(map, prefix + "Gpu", this.Gpu);
            this.SetParamSimple(map, prefix + "ResourceLabels", this.ResourceLabels);
            this.SetParamArrayObj(map, prefix + "Env.", this.Env);
            this.SetParamArrayObj(map, prefix + "Labels.", this.Labels);
            this.SetParamArrayObj(map, prefix + "Tolerations.", this.Tolerations);
            this.SetParamSimple(map, prefix + "Scheduler", this.Scheduler);
            this.SetParamObj(map, prefix + "PersistentVolume.", this.PersistentVolume);
            this.SetParamSimple(map, prefix + "PreStartCommand", this.PreStartCommand);
            this.SetParamSimple(map, prefix + "RayStartParams", this.RayStartParams);
            this.SetParamSimple(map, prefix + "GpuCore", this.GpuCore);
            this.SetParamSimple(map, prefix + "GpuMemory", this.GpuMemory);
            this.SetParamSimple(map, prefix + "GpuShareScheme", this.GpuShareScheme);
        }
    }
}

