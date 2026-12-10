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

namespace TencentCloud.Wedata.V20210820.Models
{
    using System.Collections.Generic;

    public class Apply : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>申请人id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApplicantId")]
        public string ApplicantId{ get; set; }

        /// <summary>
        /// <p>申请人名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApplicantName")]
        public string ApplicantName{ get; set; }

        /// <summary>
        /// <p>审批备注</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Remark")]
        public string Remark{ get; set; }

        /// <summary>
        /// <p>审批分类key</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApproveClassification")]
        public string ApproveClassification{ get; set; }

        /// <summary>
        /// <p>审批单id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApproveId")]
        public string ApproveId{ get; set; }

        /// <summary>
        /// <p>审批类型key</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApproveType")]
        public string ApproveType{ get; set; }

        /// <summary>
        /// <p>申请原因</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Reason")]
        public string Reason{ get; set; }

        /// <summary>
        /// <p>创建时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>审批时间</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApproveTime")]
        public string ApproveTime{ get; set; }

        /// <summary>
        /// <p>审批分类名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApproveClassificationName")]
        public string ApproveClassificationName{ get; set; }

        /// <summary>
        /// <p>状态</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>审批类型名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApproveTypeName")]
        public string ApproveTypeName{ get; set; }

        /// <summary>
        /// <p>审批异常或者失败信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ErrorMessage")]
        public string ErrorMessage{ get; set; }

        /// <summary>
        /// <p>申请名称</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApplyName")]
        public string ApplyName{ get; set; }

        /// <summary>
        /// <p>审批人id</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApproverId")]
        public string ApproverId{ get; set; }

        /// <summary>
        /// <p>审批人名称</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApproverName")]
        public string ApproverName{ get; set; }

        /// <summary>
        /// <p>审批所属项目</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApproveProjectName")]
        public string ApproveProjectName{ get; set; }

        /// <summary>
        /// <p>审批id</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApplyId")]
        public string ApplyId{ get; set; }

        /// <summary>
        /// <p>扩展字段</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Metadata")]
        public string Metadata{ get; set; }

        /// <summary>
        /// <p>创建时间</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTimestamp")]
        public ulong? CreateTimestamp{ get; set; }

        /// <summary>
        /// <p>审批时间</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApproveTimestamp")]
        public ulong? ApproveTimestamp{ get; set; }

        /// <summary>
        /// <p>审批扩展码</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApproveCode")]
        public string ApproveCode{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ApplicantId", this.ApplicantId);
            this.SetParamSimple(map, prefix + "ApplicantName", this.ApplicantName);
            this.SetParamSimple(map, prefix + "Remark", this.Remark);
            this.SetParamSimple(map, prefix + "ApproveClassification", this.ApproveClassification);
            this.SetParamSimple(map, prefix + "ApproveId", this.ApproveId);
            this.SetParamSimple(map, prefix + "ApproveType", this.ApproveType);
            this.SetParamSimple(map, prefix + "Reason", this.Reason);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "ApproveTime", this.ApproveTime);
            this.SetParamSimple(map, prefix + "ApproveClassificationName", this.ApproveClassificationName);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "ApproveTypeName", this.ApproveTypeName);
            this.SetParamSimple(map, prefix + "ErrorMessage", this.ErrorMessage);
            this.SetParamSimple(map, prefix + "ApplyName", this.ApplyName);
            this.SetParamSimple(map, prefix + "ApproverId", this.ApproverId);
            this.SetParamSimple(map, prefix + "ApproverName", this.ApproverName);
            this.SetParamSimple(map, prefix + "ApproveProjectName", this.ApproveProjectName);
            this.SetParamSimple(map, prefix + "ApplyId", this.ApplyId);
            this.SetParamSimple(map, prefix + "Metadata", this.Metadata);
            this.SetParamSimple(map, prefix + "CreateTimestamp", this.CreateTimestamp);
            this.SetParamSimple(map, prefix + "ApproveTimestamp", this.ApproveTimestamp);
            this.SetParamSimple(map, prefix + "ApproveCode", this.ApproveCode);
        }
    }
}

