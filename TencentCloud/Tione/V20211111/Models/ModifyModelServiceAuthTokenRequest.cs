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

    public class ModifyModelServiceAuthTokenRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>服务组 id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceGroupId")]
        public string ServiceGroupId{ get; set; }

        /// <summary>
        /// <p>TI工作空间ID</p><p>使用非默认空间必须填写工作空间ID，使用默认空间无需填写工作空间ID。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TiProjectId")]
        public string TiProjectId{ get; set; }

        /// <summary>
        /// <p>是否需要重置，如果为 true，重置 token 值</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NeedReset")]
        public bool? NeedReset{ get; set; }

        /// <summary>
        /// <p>AuthToken 数据</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthToken")]
        public AuthToken AuthToken{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ServiceGroupId", this.ServiceGroupId);
            this.SetParamSimple(map, prefix + "TiProjectId", this.TiProjectId);
            this.SetParamSimple(map, prefix + "NeedReset", this.NeedReset);
            this.SetParamObj(map, prefix + "AuthToken.", this.AuthToken);
        }
    }
}

