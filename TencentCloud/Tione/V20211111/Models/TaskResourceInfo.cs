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

namespace TencentCloud.Tione.V20211111.Models
{
    using System.Collections.Generic;

    public class TaskResourceInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>单节点 CPU 资源，单位：1/1000 核</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CpuNum")]
        public long? CpuNum{ get; set; }

        /// <summary>
        /// <p>单节点内存资源，单位：1 MB</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Memory")]
        public long? Memory{ get; set; }

        /// <summary>
        /// <p>单节点 GPU 数量，单位：1/100 卡</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GpuNum")]
        public long? GpuNum{ get; set; }

        /// <summary>
        /// <p>节点 GPU 类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GpuType")]
        public string GpuType{ get; set; }

        /// <summary>
        /// <p>节点数量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceCount")]
        public long? InstanceCount{ get; set; }

        /// <summary>
        /// <p>是否开启 RDMA</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableRDMA")]
        public bool? EnableRDMA{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "CpuNum", this.CpuNum);
            this.SetParamSimple(map, prefix + "Memory", this.Memory);
            this.SetParamSimple(map, prefix + "GpuNum", this.GpuNum);
            this.SetParamSimple(map, prefix + "GpuType", this.GpuType);
            this.SetParamSimple(map, prefix + "InstanceCount", this.InstanceCount);
            this.SetParamSimple(map, prefix + "EnableRDMA", this.EnableRDMA);
        }
    }
}

