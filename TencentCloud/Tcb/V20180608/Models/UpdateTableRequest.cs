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

namespace TencentCloud.Tcb.V20180608.Models
{
    using System.Collections.Generic;

    public class UpdateTableRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>表名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TableName")]
        public string TableName{ get; set; }

        /// <summary>
        /// <p>FlexDB实例ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tag")]
        public string Tag{ get; set; }

        /// <summary>
        /// <p>待删除索引信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DropIndexes")]
        public DropIndex[] DropIndexes{ get; set; }

        /// <summary>
        /// <p>待创建索引信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateIndexes")]
        public CreateIndex[] CreateIndexes{ get; set; }

        /// <summary>
        /// <p>云开发环境ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnvId")]
        public string EnvId{ get; set; }

        /// <summary>
        /// <p>MongoDB连接器配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MongoConnector")]
        public MongoConnector MongoConnector{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TableName", this.TableName);
            this.SetParamSimple(map, prefix + "Tag", this.Tag);
            this.SetParamArrayObj(map, prefix + "DropIndexes.", this.DropIndexes);
            this.SetParamArrayObj(map, prefix + "CreateIndexes.", this.CreateIndexes);
            this.SetParamSimple(map, prefix + "EnvId", this.EnvId);
            this.SetParamObj(map, prefix + "MongoConnector.", this.MongoConnector);
        }
    }
}

