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

namespace TencentCloud.Cfg.V20210820.Models
{
    using System.Collections.Generic;

    public class ResourceOffline : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 资源ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceId")]
        public long? ResourceId{ get; set; }

        /// <summary>
        /// 资源下线时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceDeleteTime")]
        public string ResourceDeleteTime{ get; set; }

        /// <summary>
        /// 资源下线提示
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceDeleteMessage")]
        public string ResourceDeleteMessage{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ResourceId", this.ResourceId);
            this.SetParamSimple(map, prefix + "ResourceDeleteTime", this.ResourceDeleteTime);
            this.SetParamSimple(map, prefix + "ResourceDeleteMessage", this.ResourceDeleteMessage);
        }
    }
}

