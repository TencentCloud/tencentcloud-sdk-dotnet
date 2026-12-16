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

namespace TencentCloud.Teo.V20220901.Models
{
    using System.Collections.Generic;

    public class ModifyLogStoreRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>待修改的日志库所属站点 ID。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneId")]
        public string ZoneId{ get; set; }

        /// <summary>
        /// <p>待修改的日志库 ID 。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogStoreId")]
        public string LogStoreId{ get; set; }

        /// <summary>
        /// <p>日志库内日志留存时长，单位：天。可选值：<ul><li>31 ；</li><li>183 ；</li><li>365 。</li></ul><strong>注意</strong>：修改日志存储时长后，已有日志与新增日志将统一按照修改后存储时长淘汰，预计 24 小时左右生效。<strong>上一次修改生效前不可再次修改，请谨慎修改</strong>。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RetentionDays")]
        public long? RetentionDays{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ZoneId", this.ZoneId);
            this.SetParamSimple(map, prefix + "LogStoreId", this.LogStoreId);
            this.SetParamSimple(map, prefix + "RetentionDays", this.RetentionDays);
        }
    }
}

