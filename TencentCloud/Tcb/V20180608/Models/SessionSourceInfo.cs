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

    public class SessionSourceInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>session 来源</p><p>枚举值：</p><ul><li>HEADER： 请求头</li><li>COOKIE： 请求cookie</li><li>QUERY_STRING： 请求query</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SessionSource")]
        public string SessionSource{ get; set; }

        /// <summary>
        /// <p>session 名称，以字母开头，非首字母可包含数字、字母、下划线、中划线，长度5-40个字符</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SessionName")]
        public string SessionName{ get; set; }

        /// <summary>
        /// <p>session 对应的路径信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SessionPath")]
        public string SessionPath{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SessionSource", this.SessionSource);
            this.SetParamSimple(map, prefix + "SessionName", this.SessionName);
            this.SetParamSimple(map, prefix + "SessionPath", this.SessionPath);
        }
    }
}

