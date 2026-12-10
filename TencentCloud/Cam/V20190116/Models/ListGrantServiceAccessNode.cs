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

namespace TencentCloud.Cam.V20190116.Models
{
    using System.Collections.Generic;

    public class ListGrantServiceAccessNode : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 服务
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Service")]
        public ListGrantServiceAccessService Service{ get; set; }

        /// <summary>
        /// 接口信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Action")]
        public ListGrantServiceAccessActionNode[] Action{ get; set; }

        /// <summary>
        /// 授权的策略
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Policy")]
        public ListGrantServiceAccessPolicy[] Policy{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "Service.", this.Service);
            this.SetParamArrayObj(map, prefix + "Action.", this.Action);
            this.SetParamArrayObj(map, prefix + "Policy.", this.Policy);
        }
    }
}

