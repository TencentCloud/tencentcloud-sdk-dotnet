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

    public class ModifyLogAnalysisAccessAutoSyncConfigRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>自动同步开关。true：开启或更新策略；false：关闭自动同步（关闭时仅传 Enabled 即可）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Enabled")]
        public bool? Enabled{ get; set; }

        /// <summary>
        /// <p>作为配置模板的源账号 AppId（Enabled=true 时必填，与 SourceMemberId 二选一或同时传入）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceAppId")]
        public ulong? SourceAppId{ get; set; }

        /// <summary>
        /// <p>自动同步目标账号范围。ALL：集团内全部成员账号（含后续新纳管账号）；SPECIFIED：指定 TargetAppIds + 后续新纳管账号</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccountScope")]
        public string AccountScope{ get; set; }

        /// <summary>
        /// <p>同步模式。1：仅同步未配置的账号；2：全部覆盖（默认 2）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SyncMode")]
        public long? SyncMode{ get; set; }

        /// <summary>
        /// <p>是否连带同步存储语言配置，默认 false</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SyncStorageLanguage")]
        public bool? SyncStorageLanguage{ get; set; }

        /// <summary>
        /// <p>显式指定的存量目标成员 AppId 列表（可选）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TargetAppIds")]
        public ulong?[] TargetAppIds{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Enabled", this.Enabled);
            this.SetParamSimple(map, prefix + "SourceAppId", this.SourceAppId);
            this.SetParamSimple(map, prefix + "AccountScope", this.AccountScope);
            this.SetParamSimple(map, prefix + "SyncMode", this.SyncMode);
            this.SetParamSimple(map, prefix + "SyncStorageLanguage", this.SyncStorageLanguage);
            this.SetParamArraySimple(map, prefix + "TargetAppIds.", this.TargetAppIds);
        }
    }
}

