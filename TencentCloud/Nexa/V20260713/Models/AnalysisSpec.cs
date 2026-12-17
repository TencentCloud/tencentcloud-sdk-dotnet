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

    public class AnalysisSpec : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 是否启用分析引擎
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Enable")]
        public bool? Enable{ get; set; }

        /// <summary>
        /// CPU核数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Cpu")]
        public long? Cpu{ get; set; }

        /// <summary>
        /// 内存大小(GB)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Memory")]
        public long? Memory{ get; set; }

        /// <summary>
        /// 节点数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeCount")]
        public long? NodeCount{ get; set; }

        /// <summary>
        /// 磁盘大小(GB)，不传时使用默认值
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiskSize")]
        public long? DiskSize{ get; set; }

        /// <summary>
        /// 存储类型，不传时默认云盘（CLOUD_SSD）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageType")]
        public string StorageType{ get; set; }

        /// <summary>
        /// 是否开启 TDE 透明数据加密，开启后不可关闭
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableEncryption")]
        public bool? EnableEncryption{ get; set; }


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
            this.SetParamSimple(map, prefix + "EnableEncryption", this.EnableEncryption);
        }
    }
}

