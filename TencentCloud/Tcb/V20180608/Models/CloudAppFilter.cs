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

namespace TencentCloud.Tcb.V20180608.Models
{
    using System.Collections.Generic;

    public class CloudAppFilter : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>云应用过滤列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceNameList")]
        public string[] ServiceNameList{ get; set; }

        /// <summary>
        /// <p>同时过滤多种类型资源</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeployTypes")]
        public string[] DeployTypes{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "ServiceNameList.", this.ServiceNameList);
            this.SetParamArraySimple(map, prefix + "DeployTypes.", this.DeployTypes);
        }
    }
}

