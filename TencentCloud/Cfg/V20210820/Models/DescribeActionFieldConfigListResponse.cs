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

namespace TencentCloud.Cfg.V20210820.Models
{
    using System.Collections.Generic;

    public class DescribeActionFieldConfigListResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 通用栏位配置列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Common")]
        public ActionFieldConfigResult[] Common{ get; set; }

        /// <summary>
        /// 动作栏位配置列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Results")]
        public ActionFieldConfigResult[] Results{ get; set; }

        /// <summary>
        /// 资源下线信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceOffline")]
        public ResourceOffline[] ResourceOffline{ get; set; }

        /// <summary>
        /// 唯一请求 ID，由服务端生成，每次请求都会返回（若请求因其他原因未能抵达服务端，则该次请求不会获得 RequestId）。定位问题时需要提供该次请求的 RequestId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArrayObj(map, prefix + "Common.", this.Common);
            this.SetParamArrayObj(map, prefix + "Results.", this.Results);
            this.SetParamArrayObj(map, prefix + "ResourceOffline.", this.ResourceOffline);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

