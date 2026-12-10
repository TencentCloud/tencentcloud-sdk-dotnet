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

    public class DescribeTokenUsageRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 子账号标识列表，用于筛选指定子账号的统计数据，不填时查询主账号下所有子账号的汇总数据
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UinAccount")]
        public string[] UinAccount{ get; set; }

        /// <summary>
        /// 登录用户主账号(集成商模式必填)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LoginUin")]
        public string LoginUin{ get; set; }

        /// <summary>
        /// 登录用户子账号(集成商模式必填)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LoginSubAccountUin")]
        public string LoginSubAccountUin{ get; set; }

        /// <summary>
        /// 知识引擎子业务类型:  FileParse(文档解析)、Embedding、Rewrite(多轮改写)、 Concurrency(并发)、KnowledgeSummary(知识总结)   KnowledgeQA(知识问答)、KnowledgeCapacity(知识库容量)、SearchEngine(搜索引擎)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubBizType")]
        public string SubBizType{ get; set; }

        /// <summary>
        /// 模型标识
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelName")]
        public string ModelName{ get; set; }

        /// <summary>
        /// 开始时间戳, 单位为秒(默认值0)(废弃)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        [System.Obsolete]
        public string StartTime{ get; set; }

        /// <summary>
        /// 结束时间戳, 单位为秒(默认值0， 必须大于开始时间戳)(废弃)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        [System.Obsolete]
        public string EndTime{ get; set; }

        /// <summary>
        /// 应用id列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppBizIds")]
        public string[] AppBizIds{ get; set; }

        /// <summary>
        /// 筛选子场景(文档解析场景使用)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubScenes")]
        public string[] SubScenes{ get; set; }

        /// <summary>
        /// 应用类型(knowledge_qa应用管理， shared_knowlege 共享知识库)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppType")]
        public string AppType{ get; set; }

        /// <summary>
        /// 空间ID，用于限定查询范围。不填时查询所有空间的数据
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpaceId")]
        public string SpaceId{ get; set; }

        /// <summary>
        /// 开始时间。Unix 时间戳，单位是秒，默认为空。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StatStartTime")]
        public long? StatStartTime{ get; set; }

        /// <summary>
        /// 结束时间。Unix 时间戳，单位是秒，默认为空。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StatEndTime")]
        public long? StatEndTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "UinAccount.", this.UinAccount);
            this.SetParamSimple(map, prefix + "LoginUin", this.LoginUin);
            this.SetParamSimple(map, prefix + "LoginSubAccountUin", this.LoginSubAccountUin);
            this.SetParamSimple(map, prefix + "SubBizType", this.SubBizType);
            this.SetParamSimple(map, prefix + "ModelName", this.ModelName);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamArraySimple(map, prefix + "AppBizIds.", this.AppBizIds);
            this.SetParamArraySimple(map, prefix + "SubScenes.", this.SubScenes);
            this.SetParamSimple(map, prefix + "AppType", this.AppType);
            this.SetParamSimple(map, prefix + "SpaceId", this.SpaceId);
            this.SetParamSimple(map, prefix + "StatStartTime", this.StatStartTime);
            this.SetParamSimple(map, prefix + "StatEndTime", this.StatEndTime);
        }
    }
}

