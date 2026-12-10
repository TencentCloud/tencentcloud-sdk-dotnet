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

namespace TencentCloud.Lke.V20231130.Models
{
    using System.Collections.Generic;

    public class CreateQACateRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 应用ID
        /// 若要操作共享知识库，传KnowledgeBizId
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BotBizId")]
        public string BotBizId{ get; set; }

        /// <summary>
        /// 父级业务ID，创建顶级分类时传字符串"0"
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ParentBizId")]
        public string ParentBizId{ get; set; }

        /// <summary>
        /// 创建的分类名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "BotBizId", this.BotBizId);
            this.SetParamSimple(map, prefix + "ParentBizId", this.ParentBizId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
        }
    }
}

