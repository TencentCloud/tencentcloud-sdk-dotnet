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

namespace TencentCloud.Makers.V20261113.Models
{
    using System.Collections.Generic;

    public class ModifyEnvironmentRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Makers 站点 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneId")]
        public string ZoneId{ get; set; }

        /// <summary>
        /// <p>项目 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectId")]
        public string ProjectId{ get; set; }

        /// <summary>
        /// <p>要修改的环境标识（不区分大小写），内置环境为 Production、Preview</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Slug")]
        public string Slug{ get; set; }

        /// <summary>
        /// <p>环境名称，2~32 个字符；内置环境不允许修改</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>关联的 Git 分支规则列表，支持 glob 通配符，单条最长 255 个字符；传入即整体替换，不能与项目内其他环境重叠</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Branches")]
        public string[] Branches{ get; set; }

        /// <summary>
        /// <p>推送关联分支时是否自动部署；对 Production 环境不生效</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoDeploy")]
        public bool? AutoDeploy{ get; set; }

        /// <summary>
        /// <p>环境专属环境变量。不传则保持不变；传入（包括空数组）则全量替换：未出现在列表中的变量会被删除，新 Key 会新增</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnvVars")]
        public EnvironmentVariableInput[] EnvVars{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ZoneId", this.ZoneId);
            this.SetParamSimple(map, prefix + "ProjectId", this.ProjectId);
            this.SetParamSimple(map, prefix + "Slug", this.Slug);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamArraySimple(map, prefix + "Branches.", this.Branches);
            this.SetParamSimple(map, prefix + "AutoDeploy", this.AutoDeploy);
            this.SetParamArrayObj(map, prefix + "EnvVars.", this.EnvVars);
        }
    }
}

