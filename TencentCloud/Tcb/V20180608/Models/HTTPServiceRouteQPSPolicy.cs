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

    public class HTTPServiceRouteQPSPolicy : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>总QPS限制，0 或者-1 表示不限制</p><p>取值范围：[100, 100000]</p><p>默认值：0</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QPSTotal")]
        public long? QPSTotal{ get; set; }

        /// <summary>
        /// <p>客户端限频配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QPSPerClient")]
        public HTTPServiceQPSPerClient QPSPerClient{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "QPSTotal", this.QPSTotal);
            this.SetParamObj(map, prefix + "QPSPerClient.", this.QPSPerClient);
        }
    }
}

