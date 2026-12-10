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

namespace TencentCloud.Ctem.V20231128.Models
{
    using System.Collections.Generic;

    public class DisplayLeakageCode : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>主键ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public long? Id{ get; set; }

        /// <summary>
        /// <p>公共字段</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DisplayToolCommon")]
        public DisplayToolCommon DisplayToolCommon{ get; set; }

        /// <summary>
        /// <p>事件名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>事件描述</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>数据源</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Source")]
        public string Source{ get; set; }

        /// <summary>
        /// <p>风险等级：1-低危 2-中危 3-高危 4-严重 5-误报</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskLevel")]
        public long? RiskLevel{ get; set; }

        /// <summary>
        /// <p>仓库名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HubName")]
        public string HubName{ get; set; }

        /// <summary>
        /// <p>链接</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Url")]
        public string Url{ get; set; }

        /// <summary>
        /// <p>截图</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Screenshot")]
        public string Screenshot{ get; set; }

        /// <summary>
        /// <p>建议</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Suggestion")]
        public string Suggestion{ get; set; }

        /// <summary>
        /// <p>关键词</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Keyword")]
        public string Keyword{ get; set; }

        /// <summary>
        /// <p>处置状态</p><p>枚举值：</p><ul><li>0： 待处理</li><li>1： 处理中</li><li>2： 已处理</li><li>3： 误报</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HandlingStatus")]
        public long? HandlingStatus{ get; set; }

        /// <summary>
        /// <p>备注</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Remark")]
        public string Remark{ get; set; }

        /// <summary>
        /// <p>仓库命名空间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RepoNamespace")]
        public string RepoNamespace{ get; set; }

        /// <summary>
        /// <p>仓库名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RepoName")]
        public string RepoName{ get; set; }

        /// <summary>
        /// <p>作者名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthorName")]
        public string AuthorName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamObj(map, prefix + "DisplayToolCommon.", this.DisplayToolCommon);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "Source", this.Source);
            this.SetParamSimple(map, prefix + "RiskLevel", this.RiskLevel);
            this.SetParamSimple(map, prefix + "HubName", this.HubName);
            this.SetParamSimple(map, prefix + "Url", this.Url);
            this.SetParamSimple(map, prefix + "Screenshot", this.Screenshot);
            this.SetParamSimple(map, prefix + "Suggestion", this.Suggestion);
            this.SetParamSimple(map, prefix + "Keyword", this.Keyword);
            this.SetParamSimple(map, prefix + "HandlingStatus", this.HandlingStatus);
            this.SetParamSimple(map, prefix + "Remark", this.Remark);
            this.SetParamSimple(map, prefix + "RepoNamespace", this.RepoNamespace);
            this.SetParamSimple(map, prefix + "RepoName", this.RepoName);
            this.SetParamSimple(map, prefix + "AuthorName", this.AuthorName);
        }
    }
}

