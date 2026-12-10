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

namespace TencentCloud.Databuddy.V20260715.Models
{
    using System.Collections.Generic;

    public class CreateCatalogRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>catalog名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>catalog类型, 可选值TABLE、MODEL、VOLUME</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// <p>工作空间唯一id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkspaceId")]
        public string WorkspaceId{ get; set; }

        /// <summary>
        /// <p>描述</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Comment")]
        public string Comment{ get; set; }

        /// <summary>
        /// <p>connection 的 ID，通过ListConnections接口获取</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConnectionId")]
        public string ConnectionId{ get; set; }

        /// <summary>
        /// <p>数据目录来源，可选（融合版新增字段），取值参考 CatalogSourceEnum：METALAKE（专业版）/ CONNECTION（分析版），不传时默认按 METALAKE 处理</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CatalogSource")]
        public string CatalogSource{ get; set; }

        /// <summary>
        /// <p>连接侧数据目录名或数据库名，三段式数据源必填，二段式数据源（如 MySQL）不填。Doris/StarRocks/TChouse-D 等 MySQL 内核三段式数据源填写 external catalog 名称；PostgreSQL/Tencent PG/GaussDB/Hologres 等 PG 内核三段式数据源填写 databaseName；MySQL 等二段式数据源不填。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConnectionCatalogName")]
        public string ConnectionCatalogName{ get; set; }

        /// <summary>
        /// 自动元数据采集配置，可选；仅适用于原接口创建 CONNECTION 直连目录，不参与目录创建逻辑。按外层 message presence 区分行为：未传时保持旧行为，仅创建目录，不创建采集任务；已传且配置合法时，目录创建成功后创建采集任务，并固定立即运行一次；显式传 {} 属于非法配置，但不阻塞目录创建、不回滚目录，目录保留且不创建采集任务。自动采集结果不扩展 CreateCatalogRsp；响应仍只返回 CatalogId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoCollectConfig")]
        public CatalogAutoCollectConfig AutoCollectConfig{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "WorkspaceId", this.WorkspaceId);
            this.SetParamSimple(map, prefix + "Comment", this.Comment);
            this.SetParamSimple(map, prefix + "ConnectionId", this.ConnectionId);
            this.SetParamSimple(map, prefix + "CatalogSource", this.CatalogSource);
            this.SetParamSimple(map, prefix + "ConnectionCatalogName", this.ConnectionCatalogName);
            this.SetParamObj(map, prefix + "AutoCollectConfig.", this.AutoCollectConfig);
        }
    }
}

