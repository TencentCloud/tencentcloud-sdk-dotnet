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

namespace TencentCloud.Ags.V20250920.Models
{
    using System.Collections.Generic;

    public class AsyncTaskResizeDetails : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>是否保留进程内存。当前仅支持 false，恢复后需重新启动业务进程。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PreserveMemory")]
        public bool? PreserveMemory{ get; set; }

        /// <summary>
        /// <p>本次变配前的主容器规格。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceResources")]
        public ResizeResources SourceResources{ get; set; }

        /// <summary>
        /// <p>本次变配请求指定的主容器目标规格。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TargetResources")]
        public ResizeResources TargetResources{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "PreserveMemory", this.PreserveMemory);
            this.SetParamObj(map, prefix + "SourceResources.", this.SourceResources);
            this.SetParamObj(map, prefix + "TargetResources.", this.TargetResources);
        }
    }
}

