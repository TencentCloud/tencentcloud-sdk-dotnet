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

    public class SpecItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>规格编码，格式为 {CPU}C{内存}G，如 1C2G。宽表引擎下同一编码可能对应云盘和本地盘两种档位，需结合 StorageType 区分</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpecCode")]
        public string SpecCode{ get; set; }

        /// <summary>
        /// <p>规格名称。宽表引擎当前不返回名称，该字段为空字符串</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpecName")]
        public string SpecName{ get; set; }

        /// <summary>
        /// <p>CPU 核数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Cpu")]
        public long? Cpu{ get; set; }

        /// <summary>
        /// <p>内存大小(GB)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Memory")]
        public long? Memory{ get; set; }

        /// <summary>
        /// <p>默认磁盘大小(GB)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Disk")]
        public long? Disk{ get; set; }

        /// <summary>
        /// <p>磁盘大小下限(GB)，创建实例时 DiskSize 的取值下限</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiskMin")]
        public long? DiskMin{ get; set; }

        /// <summary>
        /// <p>磁盘大小上限(GB)，创建实例时 DiskSize 的取值上限</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiskMax")]
        public long? DiskMax{ get; set; }

        /// <summary>
        /// <p>节点数下限，创建实例时 NodeCount 的取值下限</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeMin")]
        public long? NodeMin{ get; set; }

        /// <summary>
        /// <p>节点数上限，创建实例时 NodeCount 的取值上限</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeMax")]
        public long? NodeMax{ get; set; }

        /// <summary>
        /// <p>支持的磁盘类型。取值：CLOUD_PREMIUM-高性能云盘、CLOUD_SSD-云盘、CLOUD_HSSD-增强型云盘。宽表引擎固定返回空数组，盘型请看 StorageType</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiskTypes")]
        public string[] DiskTypes{ get; set; }

        /// <summary>
        /// <p>宽表盘型，仅 Engine=WideTable 时返回。取值：CLOUD_SSD-云盘、LOCAL_SSD-本地SSD盘</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageType")]
        public string StorageType{ get; set; }

        /// <summary>
        /// <p>宽表规格类型（CPU:内存），仅 Engine=WideTable 时返回。取值：1:2、1:4，仅供展示筛选，创建实例时无需传入</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpecType")]
        public string SpecType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SpecCode", this.SpecCode);
            this.SetParamSimple(map, prefix + "SpecName", this.SpecName);
            this.SetParamSimple(map, prefix + "Cpu", this.Cpu);
            this.SetParamSimple(map, prefix + "Memory", this.Memory);
            this.SetParamSimple(map, prefix + "Disk", this.Disk);
            this.SetParamSimple(map, prefix + "DiskMin", this.DiskMin);
            this.SetParamSimple(map, prefix + "DiskMax", this.DiskMax);
            this.SetParamSimple(map, prefix + "NodeMin", this.NodeMin);
            this.SetParamSimple(map, prefix + "NodeMax", this.NodeMax);
            this.SetParamArraySimple(map, prefix + "DiskTypes.", this.DiskTypes);
            this.SetParamSimple(map, prefix + "StorageType", this.StorageType);
            this.SetParamSimple(map, prefix + "SpecType", this.SpecType);
        }
    }
}

