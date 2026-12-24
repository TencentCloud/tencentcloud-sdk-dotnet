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

    public class DescribeLogAnalysisAccessAutoSyncConfigResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>自动同步开关。true：开启；false：关闭</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Enabled")]
        public bool? Enabled{ get; set; }

        /// <summary>
        /// <p>作为配置模板的源账号 AppId</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceAppId")]
        public ulong? SourceAppId{ get; set; }

        /// <summary>
        /// <p>自动同步目标账号范围。ALL：全部集团成员账号；SPECIFIED：指定成员 + 新纳管账号自动纳入</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccountScope")]
        public string AccountScope{ get; set; }

        /// <summary>
        /// <p>同步模式。1：仅同步未配置的账号；2：全部覆盖</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SyncMode")]
        public long? SyncMode{ get; set; }

        /// <summary>
        /// <p>是否同步存储语言配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SyncStorageLanguage")]
        public bool? SyncStorageLanguage{ get; set; }

        /// <summary>
        /// <p>显式指定的目标成员 AppId 列表（AccountScope=ALL 时可为空）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TargetAppIds")]
        public ulong?[] TargetAppIds{ get; set; }

        /// <summary>
        /// <p>策略最近更新时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }

        /// <summary>
        /// 唯一请求 ID，由服务端生成，每次请求都会返回（若请求因其他原因未能抵达服务端，则该次请求不会获得 RequestId）。定位问题时需要提供该次请求的 RequestId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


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
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

