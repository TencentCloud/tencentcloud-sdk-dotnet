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

    public class ListQaItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 问答ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QaBizId")]
        public string QaBizId{ get; set; }

        /// <summary>
        /// 问题
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Question")]
        public string Question{ get; set; }

        /// <summary>
        /// 答案
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Answer")]
        public string Answer{ get; set; }

        /// <summary>
        /// 来源
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Source")]
        public long? Source{ get; set; }

        /// <summary>
        /// 来源描述
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceDesc")]
        public string SourceDesc{ get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public long? Status{ get; set; }

        /// <summary>
        /// 状态描述
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StatusDesc")]
        public string StatusDesc{ get; set; }

        /// <summary>
        /// 文档ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DocBizId")]
        public string DocBizId{ get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// 是否允许编辑
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsAllowEdit")]
        public bool? IsAllowEdit{ get; set; }

        /// <summary>
        /// 是否允许删除
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsAllowDelete")]
        public bool? IsAllowDelete{ get; set; }

        /// <summary>
        /// 是否允许校验
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsAllowAccept")]
        public bool? IsAllowAccept{ get; set; }

        /// <summary>
        /// 文档名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileName")]
        public string FileName{ get; set; }

        /// <summary>
        /// 文档类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileType")]
        public string FileType{ get; set; }

        /// <summary>
        /// 问答字符数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QaCharSize")]
        public string QaCharSize{ get; set; }

        /// <summary>
        /// 有效开始时间，unix时间戳
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpireStart")]
        public string ExpireStart{ get; set; }

        /// <summary>
        /// 有效结束时间，unix时间戳，0代表永久有效
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpireEnd")]
        public string ExpireEnd{ get; set; }

        /// <summary>
        /// 属性标签适用范围 1：全部，2：按条件
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AttrRange")]
        public long? AttrRange{ get; set; }

        /// <summary>
        /// 属性标签
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AttrLabels")]
        public AttrLabel[] AttrLabels{ get; set; }

        /// <summary>
        /// 相似问个数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SimilarQuestionNum")]
        public ulong? SimilarQuestionNum{ get; set; }

        /// <summary>
        /// 返回问答关联的相似问,联动搜索,仅展示一条
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SimilarQuestionTips")]
        public string SimilarQuestionTips{ get; set; }

        /// <summary>
        /// 问答是否停用，false:未停用，ture:已停用
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsDisabled")]
        public bool? IsDisabled{ get; set; }

        /// <summary>
        /// 员工名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StaffName")]
        public string StaffName{ get; set; }

        /// <summary>
        /// 问答生效域: 1-不生效；2-仅开发域生效；3-仅发布域生效；4-开发域和发布域均生效
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableScope")]
        public long? EnableScope{ get; set; }

        /// <summary>
        /// 问答关联的文档生效域：1-不生效；2-仅开发域生效；3-仅发布域生效；4-开发域和发布域均生效。
        /// 若问答未关联文档，则该字段值同问答生效域。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DocEnableScope")]
        public long? DocEnableScope{ get; set; }

        /// <summary>
        /// 问答大小（含相似问），单位：字节
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QaSize")]
        public string QaSize{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "QaBizId", this.QaBizId);
            this.SetParamSimple(map, prefix + "Question", this.Question);
            this.SetParamSimple(map, prefix + "Answer", this.Answer);
            this.SetParamSimple(map, prefix + "Source", this.Source);
            this.SetParamSimple(map, prefix + "SourceDesc", this.SourceDesc);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "StatusDesc", this.StatusDesc);
            this.SetParamSimple(map, prefix + "DocBizId", this.DocBizId);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "IsAllowEdit", this.IsAllowEdit);
            this.SetParamSimple(map, prefix + "IsAllowDelete", this.IsAllowDelete);
            this.SetParamSimple(map, prefix + "IsAllowAccept", this.IsAllowAccept);
            this.SetParamSimple(map, prefix + "FileName", this.FileName);
            this.SetParamSimple(map, prefix + "FileType", this.FileType);
            this.SetParamSimple(map, prefix + "QaCharSize", this.QaCharSize);
            this.SetParamSimple(map, prefix + "ExpireStart", this.ExpireStart);
            this.SetParamSimple(map, prefix + "ExpireEnd", this.ExpireEnd);
            this.SetParamSimple(map, prefix + "AttrRange", this.AttrRange);
            this.SetParamArrayObj(map, prefix + "AttrLabels.", this.AttrLabels);
            this.SetParamSimple(map, prefix + "SimilarQuestionNum", this.SimilarQuestionNum);
            this.SetParamSimple(map, prefix + "SimilarQuestionTips", this.SimilarQuestionTips);
            this.SetParamSimple(map, prefix + "IsDisabled", this.IsDisabled);
            this.SetParamSimple(map, prefix + "StaffName", this.StaffName);
            this.SetParamSimple(map, prefix + "EnableScope", this.EnableScope);
            this.SetParamSimple(map, prefix + "DocEnableScope", this.DocEnableScope);
            this.SetParamSimple(map, prefix + "QaSize", this.QaSize);
        }
    }
}

