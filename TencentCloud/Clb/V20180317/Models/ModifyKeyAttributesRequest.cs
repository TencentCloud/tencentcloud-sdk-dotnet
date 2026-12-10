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

namespace TencentCloud.Clb.V20180317.Models
{
    using System.Collections.Generic;

    public class ModifyKeyAttributesRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>模型路由实例ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelRouterId")]
        public string ModelRouterId{ get; set; }

        /// <summary>
        /// <p>API Key的ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KeyId")]
        public string KeyId{ get; set; }

        /// <summary>
        /// <p>Key的名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KeyName")]
        public string KeyName{ get; set; }

        /// <summary>
        /// <p>限速配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RateLimitConfig")]
        public RateLimitConfigForKey RateLimitConfig{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ModelRouterId", this.ModelRouterId);
            this.SetParamSimple(map, prefix + "KeyId", this.KeyId);
            this.SetParamSimple(map, prefix + "KeyName", this.KeyName);
            this.SetParamObj(map, prefix + "RateLimitConfig.", this.RateLimitConfig);
        }
    }
}

