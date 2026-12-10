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

namespace TencentCloud.Vod.V20180717.Models
{
    using System.Collections.Generic;

    public class KnowledgeBasesInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>当前媒资当导入的知识库列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Bases")]
        public string[] Bases{ get; set; }

        /// <summary>
        /// <p>知识库中媒体分析信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KnowledgeAnalysisInfos")]
        public KnowledgeAnalysisInfo[] KnowledgeAnalysisInfos{ get; set; }

        /// <summary>
        /// <p>当前媒资当导入的知识库列表，以及使用的解析模板等详细信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KnowledgeBaseDetails")]
        public KnowledgeBaseDetail[] KnowledgeBaseDetails{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "Bases.", this.Bases);
            this.SetParamArrayObj(map, prefix + "KnowledgeAnalysisInfos.", this.KnowledgeAnalysisInfos);
            this.SetParamArrayObj(map, prefix + "KnowledgeBaseDetails.", this.KnowledgeBaseDetails);
        }
    }
}

