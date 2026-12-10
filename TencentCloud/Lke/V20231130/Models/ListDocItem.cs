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

    public class ListDocItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 文档ID
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DocBizId")]
        public string DocBizId{ get; set; }

        /// <summary>
        /// 文件名称
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileName")]
        public string FileName{ get; set; }

        /// <summary>
        /// 重命名的新文档名称，在重命名提交之后，文档发布之前都是这个名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NewName")]
        public string NewName{ get; set; }

        /// <summary>
        /// 文件类型
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileType")]
        public string FileType{ get; set; }

        /// <summary>
        /// cos路径
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CosUrl")]
        public string CosUrl{ get; set; }

        /// <summary>
        /// 更新时间
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }

        /// <summary>
        /// 文档状态
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public long? Status{ get; set; }

        /// <summary>
        /// 文档状态描述
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StatusDesc")]
        public string StatusDesc{ get; set; }

        /// <summary>
        /// 原因
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Reason")]
        public string Reason{ get; set; }

        /// <summary>
        /// 答案中是否引用
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsRefer")]
        public bool? IsRefer{ get; set; }

        /// <summary>
        /// 问答对数量
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QaNum")]
        public long? QaNum{ get; set; }

        /// <summary>
        /// 是否已删除
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsDeleted")]
        public bool? IsDeleted{ get; set; }

        /// <summary>
        /// 文档来源
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Source")]
        public long? Source{ get; set; }

        /// <summary>
        /// 文档来源描述
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceDesc")]
        public string SourceDesc{ get; set; }

        /// <summary>
        /// 是否允许重新生成
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsAllowRestart")]
        public bool? IsAllowRestart{ get; set; }

        /// <summary>
        /// qa是否已删除
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsDeletedQa")]
        public bool? IsDeletedQa{ get; set; }

        /// <summary>
        /// 问答是否生成中
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsCreatingQa")]
        public bool? IsCreatingQa{ get; set; }

        /// <summary>
        /// 是否允许删除
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsAllowDelete")]
        public bool? IsAllowDelete{ get; set; }

        /// <summary>
        /// 是否允许操作引用开关
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsAllowRefer")]
        public bool? IsAllowRefer{ get; set; }

        /// <summary>
        /// 问答是否生成过
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsCreatedQa")]
        public bool? IsCreatedQa{ get; set; }

        /// <summary>
        /// 文档字符量
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DocCharSize")]
        public string DocCharSize{ get; set; }

        /// <summary>
        /// 属性标签适用范围
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AttrRange")]
        public ulong? AttrRange{ get; set; }

        /// <summary>
        /// 属性标签
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AttrLabels")]
        public AttrLabel[] AttrLabels{ get; set; }

        /// <summary>
        /// 是否允许编辑
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsAllowEdit")]
        public bool? IsAllowEdit{ get; set; }

        /// <summary>
        /// 外部引用链接类型 0：系统链接 1：自定义链接
        /// 值为1时，WebUrl 字段不能为空，否则不生效。
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReferUrlType")]
        public ulong? ReferUrlType{ get; set; }

        /// <summary>
        /// 网页(或自定义链接)地址
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WebUrl")]
        public string WebUrl{ get; set; }

        /// <summary>
        /// 有效开始时间，unix时间戳
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpireStart")]
        public string ExpireStart{ get; set; }

        /// <summary>
        /// 有效结束时间，unix时间戳，0代表永久有效
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpireEnd")]
        public string ExpireEnd{ get; set; }

        /// <summary>
        /// 是否允许重试，0：否，1：是
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsAllowRetry")]
        public bool? IsAllowRetry{ get; set; }

        /// <summary>
        /// 0:文档比对处理 1:文档生成问答
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Processing")]
        public long?[] Processing{ get; set; }

        /// <summary>
        /// 文档创建落库时间
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// 文档所属分类ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CateBizId")]
        public string CateBizId{ get; set; }

        /// <summary>
        /// 文档的用户自定义ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomerKnowledgeId")]
        public string CustomerKnowledgeId{ get; set; }

        /// <summary>
        /// 文档的属性标记，0: 不做用户外部权限校验
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AttributeFlags")]
        public ulong?[] AttributeFlags{ get; set; }

        /// <summary>
        /// false:未停用，ture:已停用
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsDisabled")]
        public bool? IsDisabled{ get; set; }

        /// <summary>
        /// 员工名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StaffName")]
        public string StaffName{ get; set; }

        /// <summary>
        /// 文档生效域: 1-不生效；2-仅开发域生效；3-仅发布域生效；4-开发域和发布域均生效
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableScope")]
        public long? EnableScope{ get; set; }

        /// <summary>
        /// 文档大小，单位：字节
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DocSize")]
        public string DocSize{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DocBizId", this.DocBizId);
            this.SetParamSimple(map, prefix + "FileName", this.FileName);
            this.SetParamSimple(map, prefix + "NewName", this.NewName);
            this.SetParamSimple(map, prefix + "FileType", this.FileType);
            this.SetParamSimple(map, prefix + "CosUrl", this.CosUrl);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "StatusDesc", this.StatusDesc);
            this.SetParamSimple(map, prefix + "Reason", this.Reason);
            this.SetParamSimple(map, prefix + "IsRefer", this.IsRefer);
            this.SetParamSimple(map, prefix + "QaNum", this.QaNum);
            this.SetParamSimple(map, prefix + "IsDeleted", this.IsDeleted);
            this.SetParamSimple(map, prefix + "Source", this.Source);
            this.SetParamSimple(map, prefix + "SourceDesc", this.SourceDesc);
            this.SetParamSimple(map, prefix + "IsAllowRestart", this.IsAllowRestart);
            this.SetParamSimple(map, prefix + "IsDeletedQa", this.IsDeletedQa);
            this.SetParamSimple(map, prefix + "IsCreatingQa", this.IsCreatingQa);
            this.SetParamSimple(map, prefix + "IsAllowDelete", this.IsAllowDelete);
            this.SetParamSimple(map, prefix + "IsAllowRefer", this.IsAllowRefer);
            this.SetParamSimple(map, prefix + "IsCreatedQa", this.IsCreatedQa);
            this.SetParamSimple(map, prefix + "DocCharSize", this.DocCharSize);
            this.SetParamSimple(map, prefix + "AttrRange", this.AttrRange);
            this.SetParamArrayObj(map, prefix + "AttrLabels.", this.AttrLabels);
            this.SetParamSimple(map, prefix + "IsAllowEdit", this.IsAllowEdit);
            this.SetParamSimple(map, prefix + "ReferUrlType", this.ReferUrlType);
            this.SetParamSimple(map, prefix + "WebUrl", this.WebUrl);
            this.SetParamSimple(map, prefix + "ExpireStart", this.ExpireStart);
            this.SetParamSimple(map, prefix + "ExpireEnd", this.ExpireEnd);
            this.SetParamSimple(map, prefix + "IsAllowRetry", this.IsAllowRetry);
            this.SetParamArraySimple(map, prefix + "Processing.", this.Processing);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "CateBizId", this.CateBizId);
            this.SetParamSimple(map, prefix + "CustomerKnowledgeId", this.CustomerKnowledgeId);
            this.SetParamArraySimple(map, prefix + "AttributeFlags.", this.AttributeFlags);
            this.SetParamSimple(map, prefix + "IsDisabled", this.IsDisabled);
            this.SetParamSimple(map, prefix + "StaffName", this.StaffName);
            this.SetParamSimple(map, prefix + "EnableScope", this.EnableScope);
            this.SetParamSimple(map, prefix + "DocSize", this.DocSize);
        }
    }
}

