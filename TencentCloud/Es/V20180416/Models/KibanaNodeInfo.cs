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

namespace TencentCloud.Es.V20180416.Models
{
    using System.Collections.Generic;

    public class KibanaNodeInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Kibana节点规格
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KibanaNodeType")]
        public string KibanaNodeType{ get; set; }

        /// <summary>
        /// Kibana节点个数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KibanaNodeNum")]
        public ulong? KibanaNodeNum{ get; set; }

        /// <summary>
        /// Kibana节点CPU数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KibanaNodeCpuNum")]
        public ulong? KibanaNodeCpuNum{ get; set; }

        /// <summary>
        /// Kibana节点内存GB
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KibanaNodeMemSize")]
        public ulong? KibanaNodeMemSize{ get; set; }

        /// <summary>
        /// Kibana节点磁盘类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KibanaNodeDiskType")]
        public string KibanaNodeDiskType{ get; set; }

        /// <summary>
        /// Kibana节点磁盘大小
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KibanaNodeDiskSize")]
        public ulong? KibanaNodeDiskSize{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "KibanaNodeType", this.KibanaNodeType);
            this.SetParamSimple(map, prefix + "KibanaNodeNum", this.KibanaNodeNum);
            this.SetParamSimple(map, prefix + "KibanaNodeCpuNum", this.KibanaNodeCpuNum);
            this.SetParamSimple(map, prefix + "KibanaNodeMemSize", this.KibanaNodeMemSize);
            this.SetParamSimple(map, prefix + "KibanaNodeDiskType", this.KibanaNodeDiskType);
            this.SetParamSimple(map, prefix + "KibanaNodeDiskSize", this.KibanaNodeDiskSize);
        }
    }
}

