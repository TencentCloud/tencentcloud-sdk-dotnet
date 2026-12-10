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

    public class UserLogConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 拉取模式
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PullMode")]
        public string PullMode{ get; set; }

        /// <summary>
        /// 跨账号拉取配置 【后端校验】 PullMode == `CROSS_ACCOUNT` 时必填
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CrossAccountConfig")]
        public CrossAccountConfig CrossAccountConfig{ get; set; }

        /// <summary>
        /// 跨账号拉取的 CLS 地域
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Region")]
        public string Region{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "PullMode", this.PullMode);
            this.SetParamObj(map, prefix + "CrossAccountConfig.", this.CrossAccountConfig);
            this.SetParamSimple(map, prefix + "Region", this.Region);
        }
    }
}

