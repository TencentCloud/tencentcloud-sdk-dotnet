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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class CosRiskActionInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 接口名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ActionName")]
        public string ActionName{ get; set; }

        /// <summary>
        /// 接口名中文
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ActionNameCn")]
        public string ActionNameCn{ get; set; }

        /// <summary>
        /// 调用次数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InvokeCount")]
        public long? InvokeCount{ get; set; }

        /// <summary>
        /// 最后访问时间Unix时间单位毫秒
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ActionAccessTime")]
        public long? ActionAccessTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ActionName", this.ActionName);
            this.SetParamSimple(map, prefix + "ActionNameCn", this.ActionNameCn);
            this.SetParamSimple(map, prefix + "InvokeCount", this.InvokeCount);
            this.SetParamSimple(map, prefix + "ActionAccessTime", this.ActionAccessTime);
        }
    }
}

