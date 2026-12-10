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

namespace TencentCloud.Bh.V20230418.Models
{
    using System.Collections.Generic;

    public class CreateUserDirectoryRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>目录id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DirId")]
        public ulong? DirId{ get; set; }

        /// <summary>
        /// <p>目录名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DirName")]
        public string DirName{ get; set; }

        /// <summary>
        /// <p>ioa分组信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserOrgSet")]
        public UserOrg[] UserOrgSet{ get; set; }

        /// <summary>
        /// <p>ioa关联用户源类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Source")]
        public ulong? Source{ get; set; }

        /// <summary>
        /// <p>ioa关联用户源名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceName")]
        public string SourceName{ get; set; }

        /// <summary>
        /// <p>目录包含用户数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserCount")]
        public ulong? UserCount{ get; set; }

        /// <summary>
        /// <p>是否开启自动同步</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoSync")]
        public bool? AutoSync{ get; set; }

        /// <summary>
        /// <p>同步周期（5段式 crontab 表达式）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SyncCron")]
        public string SyncCron{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DirId", this.DirId);
            this.SetParamSimple(map, prefix + "DirName", this.DirName);
            this.SetParamArrayObj(map, prefix + "UserOrgSet.", this.UserOrgSet);
            this.SetParamSimple(map, prefix + "Source", this.Source);
            this.SetParamSimple(map, prefix + "SourceName", this.SourceName);
            this.SetParamSimple(map, prefix + "UserCount", this.UserCount);
            this.SetParamSimple(map, prefix + "AutoSync", this.AutoSync);
            this.SetParamSimple(map, prefix + "SyncCron", this.SyncCron);
        }
    }
}

