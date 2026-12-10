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

namespace TencentCloud.Tdcpg.V20211118.Models
{
    using System.Collections.Generic;

    public class ModifyClusterInstancesSpecRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 集群ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterId")]
        public string ClusterId{ get; set; }

        /// <summary>
        /// 实例ID列表，目前只支持单个实例修改
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceIdSet")]
        public string[] InstanceIdSet{ get; set; }

        /// <summary>
        /// 修改后的CPU核数。取值参考文档【购买指南】
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CPU")]
        public ulong? CPU{ get; set; }

        /// <summary>
        /// 修改后的内存大小，单位GiB。取值参考文档【购买指南】
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Memory")]
        public ulong? Memory{ get; set; }

        /// <summary>
        /// 操作时机
        ///  - IMMEDIATE：立即执行 
        ///  - MAINTAIN_PERIOD：维护窗口期执行
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OperationTiming")]
        public string OperationTiming{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ClusterId", this.ClusterId);
            this.SetParamArraySimple(map, prefix + "InstanceIdSet.", this.InstanceIdSet);
            this.SetParamSimple(map, prefix + "CPU", this.CPU);
            this.SetParamSimple(map, prefix + "Memory", this.Memory);
            this.SetParamSimple(map, prefix + "OperationTiming", this.OperationTiming);
        }
    }
}

