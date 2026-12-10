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

    public class DestroyEnvRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 环境Id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnvId")]
        public string EnvId{ get; set; }

        /// <summary>
        /// 针对预付费 删除隔离中的环境时要传true 正常环境直接跳过隔离期删除
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsForce")]
        public bool? IsForce{ get; set; }

        /// <summary>
        /// 是否绕过资源检查，资源包等额外资源，默认为false，如果为true，则不检查资源是否有数据，直接删除。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BypassCheck")]
        public bool? BypassCheck{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "EnvId", this.EnvId);
            this.SetParamSimple(map, prefix + "IsForce", this.IsForce);
            this.SetParamSimple(map, prefix + "BypassCheck", this.BypassCheck);
        }
    }
}

