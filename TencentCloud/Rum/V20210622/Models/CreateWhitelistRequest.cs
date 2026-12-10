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

namespace TencentCloud.Rum.V20210622.Models
{
    using System.Collections.Generic;

    public class CreateWhitelistRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>实例ID：taw-123</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceID")]
        public string InstanceID{ get; set; }

        /// <summary>
        /// <p>备注（暂未作字节数限制）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Remark")]
        public string Remark{ get; set; }

        /// <summary>
        /// <p>uin：业务方标识</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WhitelistUin")]
        public string WhitelistUin{ get; set; }

        /// <summary>
        /// <p>业务方标识</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Aid")]
        public string Aid{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceID", this.InstanceID);
            this.SetParamSimple(map, prefix + "Remark", this.Remark);
            this.SetParamSimple(map, prefix + "WhitelistUin", this.WhitelistUin);
            this.SetParamSimple(map, prefix + "Aid", this.Aid);
        }
    }
}

